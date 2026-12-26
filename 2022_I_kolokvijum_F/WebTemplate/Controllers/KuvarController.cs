namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KuvarController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KuvarController(IspitContext context)
    {
        Context = context;
    }

    //Dodavanje kuvara u bazu podataka
    [HttpPost("DodavanjeKuvara")]
    public async Task<ActionResult> DodavanjeKuvara([FromBody] Kuvar k)
    {
        try
        {
            //provera da nije prazan obj
            if (k == null)
            {
                return StatusCode(400, "Nedovoljno unesenih podataka");
            }

            await Context.KuvarTB.AddAsync(k);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspeno dodat kuvar");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronaći ukupnu platu jednog kuvara u svim restoranima u kojima rad
    [HttpGet("UkupnaPlataKuvara/{idKuvara}")]
    public async Task<ActionResult> UkupnaPlataKuvara(int idKuvara)
    {
        try
        {
            //Provre da li kuvar postoji
            var kuvar = await Context.KuvarTB.FindAsync(idKuvara);
            if (kuvar == null)
            {
                return StatusCode(404, "Kuvar nije nadjen");
            }

            var UkupnoPare = await Context.ZaposlenjeTB
            .Where(p=> p.kuvar!.ID==kuvar.ID)
            .SumAsync(p=> p.plata);

            return Ok(UkupnoPare);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronaći kuvara koji radi u najviše restorana.
    [HttpGet("KuvarKojiRadiUNajviseRestorana")]
    public async Task<ActionResult> KuvarKojiRadiUNajviseRestorana()
    {
        try
        {
            var kuvar = await Context.KuvarTB
            .Include(p=>p.zaposlenje)
            .OrderByDescending(p=>p.zaposlenje!.Count())
            .FirstOrDefaultAsync();

            if(kuvar == null)
            {
                return StatusCode(404, "Nije nadjen");
            }

            return Ok(kuvar);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
