namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class BankaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public BankaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajBanku")]
    public async Task<ActionResult> DodajBanku([FromBody] Banka b)
    {
        try
        {

            await Context.BankeTB.AddAsync(b);
            await Context.SaveChangesAsync();

            return StatusCode(201, b);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("UkupanKapitalBanke/{IDBanke}")]
    public async Task<ActionResult> UkupanKapitalBanke(int IDBanke)
    {
        try
        {
            decimal Kapital=0;
            var banka= await Context.BankeTB.FindAsync(IDBanke);

            //Provera da li banka postoji
            if (banka == null)
            {
                return StatusCode(404, $"Banka sa id-jem {IDBanke} ne postoji!");
            }

            
            var racuni = await Context.RacunTB.Where(p =>p.banka!=null && p.banka==banka).ToListAsync();

            //Trazenje da li postoje racuni u toj banci
            if (racuni.Count() == 0)
            {
                return StatusCode(404, $"U banci sa id-jem {IDBanke}, ne postoji nijedan racun");
            }

            for(int i=0; i<racuni.Count; i++)
            {
                Kapital+= racuni[i].StanjeNaRacunu+racuni[i].KolicinaPodignutogNovca;
            }

            /*
                Kako bi moglo drugacije da se sracuna bez "for" petlje
                
                Kapital= racuni.Sum(r=> r.StanjeNaRacunu+r.KolicinaPodignutogNovca);
            */
            

            return StatusCode(200, $"Ukupni kapital banke {banka.naziv} iznosi {Kapital}");
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
