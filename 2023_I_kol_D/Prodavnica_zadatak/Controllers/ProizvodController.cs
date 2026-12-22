namespace Prodavnica_zadatak.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdavnicaController : Controller
{
    
    public DbbContext Context { get; set; }

    public ProdavnicaController(DbbContext context)
    {
        Context = context;
    }

    [HttpPost("DodajProizvod")]
    public async Task<IActionResult> DodajProizvod([FromBody] Proizvod p)
    {
        try
        {
            if (!p.Indetifikator.All(char.IsDigit))
                return BadRequest("Identifikator se mora sastojati samo od cifara.");

            await Context.Proizvodi.AddAsync(p);
            await Context.SaveChangesAsync();

            return Ok($"Uspesno dodat proizvod sa ID: {p.ID}.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    
}