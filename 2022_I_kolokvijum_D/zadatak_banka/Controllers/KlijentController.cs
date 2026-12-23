namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KlijentController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KlijentController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajKlijenta")]
    public async Task<ActionResult> DodajKlijenta([FromBody] Klijent k)
    {
        try
        {
            await Context.KlijentTB.AddAsync(k);
            await Context.SaveChangesAsync();

            return StatusCode(201, k);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
