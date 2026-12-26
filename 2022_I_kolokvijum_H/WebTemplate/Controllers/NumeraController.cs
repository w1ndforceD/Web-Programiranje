namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class NumeraController : ControllerBase
{
    public IspitContext Context { get; set; }

    public NumeraController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje numere u bazu podataka
    [HttpPost("DodavanjeNumere")]
    public async Task<ActionResult> DodavanjeNumere([FromBody] Numera n)
    {
        try
        {
            //provera da nije prosledjen prazna numera
            if (n == null)
            {
                return StatusCode(400, "Nepopunjene informacije");
            }

            await Context.NumereTB.AddAsync(n);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodata numera!");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
