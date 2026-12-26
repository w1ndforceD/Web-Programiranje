namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class VlasnikaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public VlasnikaController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje vlasnika u bazu podataka.
    [HttpPost("DodavanjeVlasnika")]
    public async Task<ActionResult> DodavanjeVlasnika([FromBody] Vlasnik v)
    {
        try
        {
            //provera da nije prazna
            if (v == null)
            {
                return StatusCode(400, "Podaci vlasnika su prazni!");
            }

            await Context.VlasnikTB.AddAsync(v);
            await Context.SaveChangesAsync();
            
            return Ok(v);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
