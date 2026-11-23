namespace Kolokvijum_Aerodromi.Controllers;

[Route("[controller]")]
[ApiController]
public class AerodromController : ControllerBase
{
    public DBContext Context {get;set;}

    public AerodromController(DBContext context)
    {
        Context=context;
    }

    
    [HttpPost("DodajAerodrom")]
    public async Task<ActionResult> DodajAerodrom([FromBody] Aerodrom aerodrom)
    {
        try
        {
            await Context.Aerodromi.AddAsync(aerodrom);
            await Context.SaveChangesAsync();
            return Ok(aerodrom);
        }catch(Exception ex)
        {
            return StatusCode(500, "Problem se desio: " + ex.Message);
        }
    }
}