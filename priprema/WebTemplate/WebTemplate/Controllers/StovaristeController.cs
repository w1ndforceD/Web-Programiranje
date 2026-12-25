namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class StovaristeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public StovaristeController(IspitContext context)
    {
        Context = context;
    }
    [HttpPost("DodavanjeStovarista")]   
    public async Task<ActionResult> DodavanjeStovarista([FromBody] Stovariste s)
    {
        try
        {
            if (s == null)
            {
                return StatusCode(404, "Stovariste nije poslato");
            }

            await Context.stovaristaTB.AddAsync(s);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesno dodato");

        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("KolicinaSvihMaterijala/{idStovariste}")]
    public async Task<ActionResult> KolicinaSvihMaterijala(int idStovariste)
    {
        try
        {
            // da li postoji stovariste
            var stovariste = await Context.stovaristaTB.FindAsync(idStovariste);
            if (stovariste == null)
            {
                return StatusCode(404, "Ne postoji stovariste");
            }

            double kolicina = Context.materijaliNaStovaristuTB.Where(p=> p.stovariste==stovariste).Sum(p=> p.kolicina);

            return StatusCode(200, kolicina);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("Prodaja/{idStovariste}/{idMaterijal}/{kolicina}")]
    public async Task<ActionResult> Prodaja(int idStovariste, int idMaterijal, int kolicina)
    {
        try
        {
            var mns= await Context.materijaliNaStovaristuTB
            .Include(p => p.materijal)
            .Where(p=> p.stovariste!.ID==idStovariste)
            .Where(p=> p.materijal!.ID==idMaterijal)
            .Where(p=> p.kolicina>= kolicina)
            .OrderBy(p => p.datum)
            .FirstOrDefaultAsync();

            if (mns == null)
            {
                return StatusCode(404, "Nema dovoljno materijala");
            }
            
            mns.kolicina-=kolicina;
            // fali cena nesto nisam video sta je napisao
            

            Context.materijaliNaStovaristuTB.Update(mns);// nemora je  nema AsNoTraciking() ne bine u promene u bazi
            await Context.SaveChangesAsync();
            return Ok();
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
