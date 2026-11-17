namespace Fakultet.Controllers;

[Route("Predmet")]
[ApiController]
public class PredmetControllers : Controller
{
    public FakultetContext Context {get;set;} // DbContext kao i guess

    public PredmetControllers(FakultetContext context)
    {
        Context = context;
    }

    // ovde pisem [Http] zahteve 
    [HttpPost("DodajPredmet")]
    public async Task<ActionResult> DodajPredmet([FromBody] Predmet predmet)
    {
        try
        {
            await Context.predmet.AddAsync(predmet);
            await Context.SaveChangesAsync();
            return Ok();
        }catch(Exception ex)
        {
            return StatusCode(500, "Pukla je baza"+ ex.Message);
        }
    }
}