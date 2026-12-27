namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class UstanovaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public UstanovaController(IspitContext context)
    {
        Context = context;
    }

    //Dodavanje ustanove
    [HttpPost("DodavanjeUstanove")]
    public async Task<ActionResult> DodavanjeUstanove([FromBody] Ustanova a)
    {
        try
        {
            //ako je prazan
            if (a == null)
            {
                return StatusCode(200, "Nedovoljno podataka za ustanovu");
            }

            await Context.UstanovaTB.AddAsync(a);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodata ustanova");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
}
