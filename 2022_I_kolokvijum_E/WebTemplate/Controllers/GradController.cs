namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class GradController : ControllerBase
{
    public IspitContext Context { get; set; }

    public GradController(IspitContext context)
    {
        Context = context;
    }

    //Dodavanje grada u bazu podataka.
    [HttpPost("DodajGrad")]
    public async Task<ActionResult> DodajGrad([FromBody] Grad g)
    {
        try
        {
            //mozda nekad potreba provera cisto da bude tu (provera da li grad sa tim nazivom postoji)
            var grad = await Context.GradoviTB.Where(p=> p.naziv == g.naziv).FirstOrDefaultAsync();
            if (grad != null)
            {
                return StatusCode(409, "Grad koji pokusavas da dodas postoji!");
            }

            /*
                Alternativna provera (bolje)

                if(await Context.GradoviTB.AnyAsync(p=> p.naziv==g.naziv)){
                    return StatusCode(409, "Grad koji pokusavas da dodas postoji!");
                }
            */
            
            await Context.GradoviTB.AddAsync(g);
            await Context.SaveChangesAsync();
            return StatusCode(201, $"Uspesno dodat grad {g.naziv}");
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
