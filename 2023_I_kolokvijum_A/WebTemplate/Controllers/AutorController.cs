namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AutorController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AutorController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje autora
    [HttpPost("DodavanjeAutora")]
    public async Task<ActionResult> DodavanjeAutora([FromBody] Autor a)
    {
        try
        {
            //Provera da nije prazan
            if (a == null)
            {
                return StatusCode(400, "Nedovoljno prosedjenih podataka");
            }

            await Context.AutoriTB.AddAsync(a);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodat autor sa id={a.ID}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
