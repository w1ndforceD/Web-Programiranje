using SQLitePCL;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RacunController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RacunController(IspitContext context)
    {
        Context = context;
    }

    [HttpPost("DodajRacun/{IDBanke}/{IDKlijenta}")]
    public async Task<ActionResult> DodajRacun([FromBody] Racun r, int IDBanke, int IDKlijenta)
    {
        try
        {
            //Provera da li postoje banka i klijent sa tim IDjevima
            var banka = await Context.BankeTB.FindAsync(IDBanke);
            if (banka == null)
            {
                return NotFound("Banka sa ovi IDjem nije pronadjena!");
            }

            var klijent = await Context.KlijentTB.FindAsync(IDKlijenta);
            if (klijent == null)
            {
                return NotFound("Klijent sa prosledjenim ID-jem ne postoji!");
            }

            r.banka=banka;
            r.klijent=klijent;

            await Context.RacunTB.AddAsync(r);
            await Context.SaveChangesAsync();

            return StatusCode(201, r);

        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("PromeniStanjeRacuna/{BrojRacuna}/{novoStanje}")]
    public async Task<ActionResult> PromeniStanjeRacuna(int BrojRacuna, decimal novoStanje)
    {
        try
        {
            //provera da li racun postoji na osnovu broja racuna
            var racun = await Context.RacunTB.Where(p => p.brojRacuna==BrojRacuna).FirstOrDefaultAsync();
            if (racun == null)
            {
                return StatusCode(404, "Racun sa ovim brojem ne postoji u sistemu!");
            }

            //Provera da li novo stanje nije nenegativno a.k.a. u minus
            if (novoStanje < 0)
            {
                return BadRequest("Koristik ne moze biti u minusu!");
            }

            if (racun.StanjeNaRacunu > novoStanje)
            {
                racun.KolicinaPodignutogNovca+= racun.StanjeNaRacunu-novoStanje;
            }

            racun.StanjeNaRacunu=novoStanje;

            await Context.SaveChangesAsync();
        
            return StatusCode(200, $"Uspesna izmena! \n Ovog meseca skinuto {racun.KolicinaPodignutogNovca}");   
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
}
