namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class MaterijalController : ControllerBase
{
    public IspitContext Context { get; set; }

    public MaterijalController(IspitContext context)
    {
        Context = context;
    }

    [HttpPost("DodavanjeMaterijal")]   
    public async Task<ActionResult> DodavanjeMaterijal([FromBody] Materijal m)
    {
        try
        {
            if (m == null)
            {
                return StatusCode(404, "Materijal nije poslat");
            }

            await Context.materijaliTB.AddAsync(m);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodato");

        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
}
