namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RestoranController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RestoranController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje restorana u bazu podataka.
    [HttpPost("DodavanjeRestorana")]
    public async Task<ActionResult> DodavanjeRestorana([FromBody] Restoran r)
    {
        try
        {
            //provera da nije prazan
            if (r == null)
            {
                return StatusCode(400, "Nedovoljno podataka");
            }

            await Context.RestoranTB.AddAsync(r);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno ubaceno u bazu");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
