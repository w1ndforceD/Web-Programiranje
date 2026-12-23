namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class BankaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public BankaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajBanku")]
    public async Task<ActionResult> DodajBanku([FromBody] Banka b)
    {
        try
        {

            await Context.BankeTB.AddAsync(b);
            await Context.SaveChangesAsync();

            return StatusCode(201, b);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
