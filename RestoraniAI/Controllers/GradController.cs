namespace RestoraniAI.Controllers;

[ApiController]
[Route("[controller]")]
public class GradController : ControllerBase
{
    public RestoranContext Context{get;set;}

    public GradController (RestoranContext context)
    {
        Context=context;
    }
    
    [HttpPost("DodavanjeGrada")]
    public async Task<ActionResult> DodavanjeGrada([FromBody] Grad grad)
    {
        
        try
        {
            await Context.Gradovi.AddAsync(grad);
            await Context.SaveChangesAsync();
            return Ok(grad);
        }catch(Exception ex)
        {
            return StatusCode(500, "Greska sa bazom " + ex.Message);
        }
    }
}