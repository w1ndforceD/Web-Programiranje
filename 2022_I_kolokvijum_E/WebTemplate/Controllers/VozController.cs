namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class VozController : ControllerBase
{
    public IspitContext Context { get; set; }

    public VozController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje voza u bazu podataka.
    [HttpPost("DodajVoz")]
    public async Task<ActionResult> DodajVoz ([FromBody] Voz v)
    {
        try
        {
            await Context.VozoviTB.AddAsync(v);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno unet voz sa id={v.ID}");
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pretragu svih vozova koji su ikada saobraćali na relaciji kojoj je početni ili
    //ciljni grad zadat kao parametar pretrage.
    [HttpGet("PretragaVozovaKojiSuSaobracaliIz/{idPolaza}")]
    public async Task<ActionResult> PretragaVozovaKojiSuSaobracaliIz(int idPolaza)
    {
        try
        {
            var PolazniGradd =  await Context.GradoviTB.FindAsync(idPolaza);
         
            //provera da li grad postoji
            if (PolazniGradd == null)
            {
                return StatusCode(404, "Grad koji ste prosledili ne postoji!");
            }


            var vozovi = await Context.SaobracaTB.Where(p=> p.PolazniGrad.ID== idPolaza || p.OdredisniGrad.ID==idPolaza).OrderBy(p=> p.ID).Select(p=> p.voz).Distinct().ToListAsync();

            if (vozovi.Count() == 0)
            {
                return StatusCode(404, "Nije nadjen nijedan voz");
            }

            return Ok(vozovi);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
