namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class MaterijalNaStovaristuController : ControllerBase
{
    public IspitContext Context { get; set; }

    public MaterijalNaStovaristuController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodavanjeMaterijalaNaStovariste/{idStovariste}/{idMaterijal}/{datum}/{kolicina}")]
    public async Task<ActionResult> DodavanjeMaterijalaNaStovariste(int idStovariste, int idMaterijal, int kolicina, DateTime datum )
    {
        try
        {
            var stovariste = await Context.stovaristaTB.FindAsync(idStovariste);
            var materijal = await Context.materijaliTB.FindAsync(idMaterijal);

            if(materijal==null || stovariste == null)
            {
                return StatusCode(404, "Nije nadjen ili stovariste ili materijal");
            }

            var ms = new MaterijalNaStovaristu
            {
                datum=datum,
                kolicina=kolicina,
                materijal=materijal,
                stovariste=stovariste
            };

            await Context.materijaliNaStovaristuTB.AddAsync(ms);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesna operacija");
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
