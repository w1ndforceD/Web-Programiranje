namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KnjigaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KnjigaController(IspitContext context)
    {
        Context = context;
    }
    
    //Dodavanje knjige
    [HttpPost("DodajKnjigu")]
    public async Task<ActionResult> DodajKnjigu([FromBody] Knjiga k)
    {
        try
        {
            if (k == null)
            {
                return BadRequest("Nepotpun");
            }

            await Context.KnjigaTB.AddAsync(k);
            await Context.SaveChangesAsync();

            return Ok();
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    // Pronalaženje svih knjiga, čijih je primeraka u biblioteci ostalo manje od 5
    [HttpGet("TraziKnjige")]
    public async Task<ActionResult> TraziKnjige()
    {
        try
        {
            var knjige = await Context.KnjigaTB.Where(p=> p.brojDostupnih<5)
            .Select(p => new
            {
                p.naslov,
                p.brojDostupnih
            }
            ).ToListAsync();

            if (knjige.Count() == 0)
            {
                return NotFound("Sve knjige su u punom stanju");
            }

            return Ok(knjige);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

}
