namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class ZaposleniController : ControllerBase
{
    public IspitContext Context { get; set; }

    public ZaposleniController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje zaposlenog
    [HttpPost("DodavanjeZaposlenog")]
    public async Task<ActionResult> DodavanjeZaposlenog([FromBody] Zaposleni z)
    {
        try
        {
            //ako je prazan
            if (z == null)
            {
                return StatusCode(400, "Nedovoljno podataka za zaposlenog");
            }

            await Context.ZaposleniTB.AddAsync(z);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodat zaposlen");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
