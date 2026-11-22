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

    //Ovo se ne trazi u zadatku ali moram nekako da vidim sta sam uradio
    [HttpGet("Listanje")]
    public async Task<ActionResult> Listanje()
    {
        try
        {
            var gradovi = await Context.Gradovi.ToListAsync();

            if (gradovi.Count() == 0)
            {
                return NotFound("Gradovi nisu dodati ili ne postoje!");
            }
            return Ok(gradovi);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Losa baza: "+ ex.Message);
        }
    }
}