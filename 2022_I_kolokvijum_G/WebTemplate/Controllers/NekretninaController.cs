namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class NekretninaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public NekretninaController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje nekretnine u bazu podataka.
    [HttpPost("DodavanjeNekretnine")]
    public async Task<ActionResult> DodavanjeNekretnine([FromBody] Nekretnina n)
    {
        try
        {
            //provera da nije prazna
            if (n == null)
            {
                return StatusCode(400, "Podaci nekretnine su prazni!");
            }

            await Context.NekretnineTB.AddAsync(n);
            await Context.SaveChangesAsync();
            
            return Ok(n);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
