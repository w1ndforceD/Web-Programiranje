using SQLitePCL;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KnjigaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KnjigaController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje knjige
    [HttpPost("DodavanjeKnjige/{idAutora}")]
    public async Task<ActionResult> DodavanjeKnjige([FromBody] Knjiga k, int idAutora)
    {
        try
        {
            var autor = await Context.AutoriTB.FindAsync(idAutora);
            if (autor == null)
            {
                return StatusCode(404, "Autor ne postoji ili nije nadjen");
            }

            //Provera da nije prazan
            if (k == null)
            {
                return StatusCode(400, "Nedovoljno prosedjenih podataka");
            }
            
            k.autor=autor;

            await Context.KnjigeTB.AddAsync(k);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodata knjiga sa id={k.ID}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    //Izmenu knjige novim podacima koji se šalju kroz telo HTTP zahteva (predpostalvljam da ne menjamo autora, nije lepo definisano)
    [HttpPut("IzmeniInformacijeOKnjizi/{idKnjige}")]
    public async Task<ActionResult> IzmeniInformacijeOKnjizi([FromBody] Knjiga k, int idKnjige)
    {
        try
        {
            //provera da li prosledjen prazan
            if(k== null)
            {
                return StatusCode(400, "Nedovoljno podatka za rad");
            }

            //provera da li postoji
            var knjiga = await Context.KnjigeTB.FindAsync(idKnjige);
            if (knjiga == null)
            {
                return StatusCode(404, "Knjiga nije nadjena ili ne postoji");
            }

            knjiga.naslov=k.naslov;
            knjiga.datumObjavljivanja=k.datumObjavljivanja;
            knjiga.brojStranica=k.brojStranica;
            knjiga.zanr=k.zanr;
            knjiga.ISBN=k.ISBN;

            Context.KnjigeTB.Update(knjiga);
            await Context.SaveChangesAsync();

            return Ok(knjiga);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Brisanje knjige iz baze podataka.
    [HttpDelete("BrisanjeKnjige/{idKnjige}")]
    public async Task<ActionResult> BrisanjeKnjige(int idKnjige)
    {
        try
        {
            //provera da li knjiga postoji
            var knjiga = await Context.KnjigeTB.FindAsync(idKnjige);
            if (knjiga == null)
            {
                return StatusCode(404, "Knjiga koju zelimo da obrisemo nije nadjena");
            }

            //provera da li ugovor postoji i brise ugovore
            var ugovor = await Context.UgovoriTB
            .Where(p=> p.knjiga!.ID==knjiga.ID)
            .ExecuteDeleteAsync();

            //brise knjigu
            Context.KnjigeTB.Remove(knjiga);
            await Context.SaveChangesAsync();


            return StatusCode(200, $"Uspesno obrisana knjiga sa id={knjiga.ID}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
