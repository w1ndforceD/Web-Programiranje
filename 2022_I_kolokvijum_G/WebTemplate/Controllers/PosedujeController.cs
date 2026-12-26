namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class PosedujeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public PosedujeController(IspitContext context)
    {
        Context = context;
    }
    
    //Kupovinu nekretnine od strane vlasnika. Nekretninu je moguće kupiti više
    //od jednog puta
    [HttpPost("KupovinaNekretnine/{idVlasnika}/{idNekretnine}")]
    public async Task<ActionResult> KupovinaNekretnine(int idVlasnika, int idNekretnine, [FromBody] Poseduje p)
    {
        try
        {
            //Provera da li postoji nekretnina
            var nekretnina = await Context.NekretnineTB.FindAsync(idNekretnine);
            if (nekretnina == null)
            {
                return StatusCode(404, "Nekretnina nije pronadjena");
            }

            //Provera da li novi vlasnik postoji
            var noviVlasnik = await Context.VlasnikTB.FindAsync(idVlasnika);
            if(noviVlasnik == null)
            {
                return StatusCode(404, "Novi vlasnik nije nadjen (nije registrovan)");
            }

            //Provera da li se ne prosledjuju prazni podaci
            if (p == null)
            {
                return StatusCode(400, "Kupovina neuspesna, podaci nisu prosledjeni");
            }

            bool vecVlasnikPostoji = await Context.PosedujeTB.AnyAsync(x=> x.nekretnina!.ID==idNekretnine);
            if (vecVlasnikPostoji==true)
            {
                nekretnina.brojPredhodnihVlasnika++;
            }
        
            p.nekretnina=nekretnina;
            p.vlasnik=noviVlasnik;

            await Context.PosedujeTB.AddAsync(p);
            await Context.SaveChangesAsync();

            return StatusCode(201, "Uspesna kupovina");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pretragu svih nekretnina koje pripadaju vlasniku koji se prosleđuje funkciji
    [HttpGet("SveNekretnineVlanika/{idVlasnika}")]
    public async Task<ActionResult> SveNekretnineVlanika(int idVlasnika)
    {
        try
        {
            //Provera da li vlasnik postoji
            var vlasnik = await Context.VlasnikTB.FindAsync(idVlasnika);
            if(vlasnik == null)
            {
                return StatusCode(404, "Vlasnik nije pronadjen");
            }

            var nekretnineKojePoseduje = await Context.PosedujeTB
            .Where(p => p.vlasnik!.ID == vlasnik.ID)
            .Select(x => x.nekretnina)
            .Distinct()
            .ToListAsync();
            //.Distinct() dodato cisto da budem siguran, ne mora

            return Ok(nekretnineKojePoseduje);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Prosečnu vrednost nekretnine, na osnovu cene prilikom svih prethodnih prodaja.
    [HttpGet("ProsenaVrednostNekretnine/{idNekretnine}")]
    public async Task<ActionResult> ProsenaVrednostNekretnine(int idNekretnine)
    {
        try
        {
            //provera da li nekretnina postoji
            var nekretnina = await Context.NekretnineTB.FindAsync(idNekretnine);
            if (nekretnina == null)
            {
                return StatusCode(404, "Nekretnina za koju se trazi prosecna vrednost nije najdena");
            }
            
            var vrednost = await Context.PosedujeTB
            .Where(p=> p.nekretnina!.ID== nekretnina.ID)
            .AverageAsync(p=> p.isplacenaVrednost);

            return Ok(vrednost);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
