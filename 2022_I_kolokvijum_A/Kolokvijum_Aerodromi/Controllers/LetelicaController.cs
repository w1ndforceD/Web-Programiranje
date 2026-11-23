namespace Kolokvijum_Aerodromi.Controllers;

[Route("[controller]")]
[ApiController]
public class LetelicaController : ControllerBase
{
    public DBContext Context {get;set;}

    public LetelicaController(DBContext context)
    {
        Context=context;
    }

    //Dodavanje letelice u bazu podataka.
    [HttpPost("DodavanjeLetelice")]
    public async Task<ActionResult> DodavanjeLetelice([FromBody] Letelica letelica)
    {
        try
        {
            await Context.Letelice.AddAsync(letelica);
            await Context.SaveChangesAsync();

            return Ok(letelica);
        }catch(Exception ex)
        {
            return StatusCode(500, "Greska: "+ex.Message);
        }
    }
}