namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IzdavackaKucaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public IzdavackaKucaController(IspitContext context)
    {
        Context = context;
    }

    //dodavanje izdavača
    [HttpPost("DodajIzdavackuKucu")]
    public async Task<ActionResult> DodajIzdavaca([FromBody] IzdavackaKuca i)
    {
        try
        {
            //Provera da nije prazan
            if (i == null)
            {
                return StatusCode(400, "Nedovoljno prosedjenih podataka");
            }

            await Context.IzdavackeKuceTB.AddAsync(i);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodata izdavacka kuca sa id={i.ID}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    //Na osnovu naziva izdavačke kuće, vraća period od izdavanja prve do izdavanja poslednje knjige za koju postoji potpisan ugovor.
    [HttpGet("VratiPeriodOdPrveKnjigeDoPoslenje/{nazivKuce}")]
    public async Task<ActionResult> VratiPeriodOdPrveKnjigeDoPoslenje(string nazivKuce)
    {
        try
        {
            if(nazivKuce == null)
            {
                return StatusCode(400, "Naziv izdavacke kuce je prazan");
            }

            //da li kuca postoji
            var kuca = await Context.IzdavackeKuceTB.Where(p=> p.nazivKuce == nazivKuce).FirstOrDefaultAsync();
            if (kuca == null)
            {
                return StatusCode(404, "Izdavacka kuca ne postoji");
            }

            var prviDatum = await Context.UgovoriTB
            .Where(p=> p.izdavackaKuca!.ID==kuca.ID)
            .OrderBy(p=> p.knjiga.datumObjavljivanja)
            .Select(p=> new
            {
                p.knjiga!.datumObjavljivanja
            })
            .FirstOrDefaultAsync();

            var drugiDatum = await Context.UgovoriTB
            .Where(p=> p.izdavackaKuca!.ID==kuca.ID)
            .OrderByDescending(p=> p.knjiga!.datumObjavljivanja)
            .Select(p=> new
            {
                p.knjiga!.datumObjavljivanja
            })
            .FirstOrDefaultAsync();

            if(prviDatum==null || drugiDatum == null)
            {
                return StatusCode(404, "Problem sa pronalaskom");
            }

            /*
                umesto where i dupliranje kod moze i ovako
                var query = Context.UgovoriTB.Where(p => p.izdavackaKuca!.ID == kuca.ID);

                if (!await query.AnyAsync())
                {
                    return StatusCode(404, "Izdavacka kuca nema ugovora");
                }

                var prviDatum = await query.MinAsync(p => p.knjiga!.datumObjavljivanja);
                var drugiDatum = await query.MaxAsync(p => p.knjiga!.datumObjavljivanja);
            */

            return StatusCode(200, $"Prvi datum {prviDatum.datumObjavljivanja}, drugi datum {drugiDatum.datumObjavljivanja}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
