namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class FakultetController : ControllerBase
{
    public IspitContext Context { get; set; }

    public FakultetController(IspitContext context)
    {
        Context = context;
    }
    
    //dodavanje fakulteta
    [HttpPost("DodajFakultet")]
    public async Task<ActionResult> DodajFakultet([FromBody] Fakultet f)
    {
        try
        {
            if(f == null)
            {
                return StatusCode(400, "Prosledjeni podaci za fakultet su prazni");
            }

            await Context.FakultetiTB.AddAsync(f);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodat fakultet sa nazivom {f.naziv}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
