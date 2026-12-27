using System.Formats.Asn1;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class UgovorController : ControllerBase
{
    public IspitContext Context { get; set; }

    public UgovorController(IspitContext context)
    {
        Context = context;
    }

    //dodavanje ugovora (ne pise da treba a koliko se secam da je reko ako ne pise da dodajem rucno, ja cu ipak da stavim ovde)
    [HttpPost("DodajUgovor/{idAutora}/{idKnjige}/{idIzdavackeKuce}")]
    public async Task<ActionResult> DodajUgovor([FromBody] Ugovor u, int idAutora, int idKnjige, int idIzdavackeKuce)
    {
        try
        {
            //Provera da nije prazan
            if (u == null)
            {
                return StatusCode(400, "Nedovoljno prosedjenih podataka");
            }

            //provera autora
            var autor = await Context.AutoriTB.FindAsync(idAutora);
            if (autor == null)
            {
                return StatusCode(404, "Autor nije pronadjen ili ne postoji");
            }

            //provera knjige
            var knjiga = await Context.KnjigeTB.FindAsync(idKnjige);
            if(knjiga == null)
            {
                return StatusCode(404, "Knjiga nije pronadjen ili ne postoji");
            }

            //provera iz. kuce
            var izdavackaKuca = await Context.IzdavackeKuceTB.FindAsync(idIzdavackeKuce);
            if(izdavackaKuca == null)
            {
                return StatusCode(404, "Izdavacka kuca nije pronadjen ili ne postoji");
            }

            u.autor=autor;
            u.knjiga=knjiga;
            u.izdavackaKuca=izdavackaKuca;

            await Context.UgovoriTB.AddAsync(u);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodat ugovor id={u.ID} i brojem ugovora {u.brojUgovora}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronalaženje informacija o svim knjigama za čije je izdavanje potpisan u periodu koji se prosleđuje putem parametar
    [HttpGet("KnjgeIzdateOdDo/{odDatuma}/{doDatuma}")]
    public async Task<ActionResult> KnjgeIzdateOdDo(DateTime odDatuma, DateTime doDatuma)
    {
        try
        {
            var knjige = await Context.UgovoriTB
            .Where(p => p.datumPotpisivanje >= odDatuma && p.datumPotpisivanje<=doDatuma)
            .Select(p=> new
            {
                p.knjiga.ID,
                p.knjiga.naslov
            })
            .Distinct()
            .ToListAsync();
            
            if(knjige.Count()== 0)
            {
                return StatusCode(404, "Ne postoje knjige koje su izdate u tom vremenskom intervalu!");
            }

            return Ok(knjige);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
