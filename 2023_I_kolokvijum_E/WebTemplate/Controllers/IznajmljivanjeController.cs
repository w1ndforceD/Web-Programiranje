namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IznajmljivanjeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public IznajmljivanjeController(IspitContext context)
    {
        Context = context;
    }

    //Iznajmljivanje knjige sa svim ograničenjima koja su iznad pomenuta. (da li je dostupna knjiga, korisnik moze MAX 5 knjiga da iznajmi)
    [HttpPost("IznajmiKnjigu/{idKorisnika}/{idKnjige}")]
    public async Task<ActionResult> IznajmiKnjigu([FromBody] Iznajmljivanje iz, int idKorisnika, int idKnjige)
    {
        try
        {
            //provera korisnika i provera da nije iznajmio vise od 5 knjiga
            var korisnik = await Context.KorisnikTB.FindAsync(idKorisnika);
            if (korisnik == null)
            {
                return StatusCode(400, "Korisnik nije pronadjen");
            }

            if (korisnik.brojIznajmljenihKnjiga == 5)
            {
                return StatusCode(409, "Korisnik vec ima iznajmljene 5 knjige");
            }

            //provera knjige i da li ih ima na stanju
            var knjiga = await Context.KnjigaTB.FindAsync(idKnjige);
            if(knjiga == null)
            {
                return StatusCode(400, "Kniga nije pronadjena");
            }

            if (knjiga.brojDostupnih == 0)
            {
                return StatusCode(409, "Trazena knjiga nije na stanju");
            }

            iz.knjiga=knjiga;
            iz.korisnik=korisnik;
            knjiga.brojDostupnih--;
            korisnik.brojIznajmljenihKnjiga++;

            await Context.IznajmljivanjeTB.AddAsync(iz);
            await Context.SaveChangesAsync();
            
            return Ok();
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Vraćanje knjige u biblioteku od strane korisnika sa izmenom statusa knjige i broja iznajmljenih knjiga korisnika
    [HttpPut("VratiKnigu/{idKnjige}/{idKorisnika}")]
    public async Task<ActionResult> VratiKnigu (int idKnjige, int idKorisnika)
    {
        try
        {
            //provera knjige
            var knjiga = await Context.KnjigaTB.FindAsync(idKnjige);
            if(knjiga == null)
            {
                return StatusCode(400, "Kniga nije pronadjena");
            }

            //provera korisnika
            var korisnik = await Context.KorisnikTB.FindAsync(idKorisnika);
            if (korisnik == null)
            {
                return StatusCode(400, "Korisnik nije pronadjen");
            }

            // i ako je mozda iznajmio vise primeraka iste knige uzece onu da vrati koju je prvu uzeo
            var iznajmljivanje = await Context.IznajmljivanjeTB
            .Where(p=> p.knjiga!.ID==knjiga.ID && p.korisnik!.ID==korisnik.ID)
            .OrderBy(p=> p.datumIznajmljivanja)
            .FirstOrDefaultAsync();

            if (iznajmljivanje == null)
            {
                return StatusCode(400, "Korisnik nema iznajmljenu knjigu ovog tipa");
            }

            knjiga.brojDostupnih++;
            Context.KnjigaTB.Update(knjiga);
            korisnik.brojIznajmljenihKnjiga--;
            Context.KorisnikTB.Update(korisnik);

            Context.IznajmljivanjeTB.Remove(iznajmljivanje);
            await Context.SaveChangesAsync();

            return Ok($"Uspesno vracenja knjiga {knjiga.naslov}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronalaženje svih korisnika koji nisu vratili knjigu pre isteka roka.
    [HttpGet("NadjiKorisnikeKojiNisuVratiliKnjiguNaVreme")]
    public async Task<ActionResult> NadjiKorisnikeKojiNisuVratiliKnjiguNaVreme()
    {
        try
        {
            var korisnici = await Context.IznajmljivanjeTB
            .Where(p => p.datumIznajmljivanja.AddDays(p.rokVracanja) < DateTime.Now)
            .Select(p => p.korisnik)
            .Distinct()
            .ToListAsync();

            if (korisnici.Count() == 0)
            {
                return Ok("Svi korisnici su vratili knjige na vrema");
            }

            return Ok(korisnici);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
