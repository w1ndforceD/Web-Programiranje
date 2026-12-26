using System.Formats.Asn1;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AutorController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AutorController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje autora u bazu podataka
    [HttpPost("DodavanjeAutora")]
    public async Task<ActionResult> DodavanjeAutora([FromBody] Autor a)
    {
        try
        {
            //provera da nije prosledjen prazna numera
            if (a == null)
            {
                return StatusCode(400, "Nepopunjene informacije");
            }

            await Context.AutoriTB.AddAsync(a);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodat autor!");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    //Pretragu svih autora koji se bave muzikom više od n godina
    [HttpGet("SviAutoriMuzikaN/{godina}")]
    public async Task<ActionResult> SviAutoriMuzikaN(int godina)
    {
        try
        {
            //provera da godina nije <0
            if (godina < 0)
            {
                return StatusCode(400, "Broj godina ne moze biti negativan broj!");
            }

            int danasnjaGodina = DateTime.Now.Year;
            danasnjaGodina-=godina;

            var autori = await Context.AutoriTB
            .Where(p=> p.godinaIzavanjaPrvogAlbuma<=danasnjaGodina)
            .Select(p => new
            {
                p.ime,
                p.prezime
            })
            .Distinct()
            .ToListAsync();

            if(autori.Count == 0)
            {
                return NotFound("Nema autora koji ispunjavanju ovaj kriterijum");
            }

            return Ok(autori);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Brisanje albuma iz baze podataka. Voditi računa o tome da se izvrši
    //promena godine izdavanja prvog albuma za svakog autora kome je taj album prvi
    [HttpDelete("BrisanjeAlbuma/{idAlbuma}")]
public async Task<ActionResult> BrisanjeAlbuma(int idAlbuma)
{
    try
    {
        
        var album = await Context.AlbumiTB
            .Include(a => a.autor)
            .Include(a => a.numere)
            .FirstOrDefaultAsync(a => a.ID == idAlbuma);

        if (album == null)
        {
            return StatusCode(404, "Album ili nije nadjen ili ne postoji");
        }

        var autor = album.autor;

        if (autor != null && album.godinaIzavanja == autor.godinaIzavanjaPrvogAlbuma)
        {
            var sledecaGodina = await Context.AlbumiTB
                .Where(p => p.autor!.ID == autor.ID && p.ID != album.ID)
                .OrderBy(p => p.godinaIzavanja)
                .Select(p => p.godinaIzavanja)
                .FirstOrDefaultAsync();

            autor.godinaIzavanjaPrvogAlbuma = sledecaGodina; // 0 ako nema drugih albuma
        }

        if (album.numere != null)
        {
            foreach (var n in album.numere)
            {
                n.album = null;
            }
        }

        Context.AlbumiTB.Remove(album);
        await Context.SaveChangesAsync();

        return Ok("Album uspesno obrisan!");
    }
    catch (Exception ex)
    {
        return StatusCode(500, ex.Message);
    }
}
}
