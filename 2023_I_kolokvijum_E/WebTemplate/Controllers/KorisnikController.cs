using System.Reflection.Metadata.Ecma335;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KorisnikController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KorisnikController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje korisnika
    [HttpPost("DodajKorisnika")]
    public async Task<ActionResult> DodajKorisnika([FromBody] Korisnik k)
    {
        try
        {
            if (k == null)
            {
                return BadRequest("Nepotpun");
            }

            await Context.KorisnikTB.AddAsync(k);
            await Context.SaveChangesAsync();

            return Ok(k);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
