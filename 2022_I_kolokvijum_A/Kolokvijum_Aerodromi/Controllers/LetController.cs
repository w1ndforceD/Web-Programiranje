using System.Security.Cryptography.X509Certificates;

namespace Kolokvijum_Aerodromi.Controllers;

[Route("[controller]")]
[ApiController]
public class LetController : ControllerBase
{
    public DBContext Context{get;set;}
    public LetController(DBContext context)
    {
        Context=context;
    }

    //Dodavanje leta sa svim potrebnim informacijama o aerodromima i letelicama u bazu podataka. (ovde trazi dosta stvari ali treba da pokupimo od zadatka da trazi i broj putnika)
    [HttpPost("DodavanjeLeta/{IDDolaznogAerodroma}/{IDPolaznogAerodroma}/{IDLetelica}")]
    public async Task<ActionResult> DodavanjeLeta(int IDPolaznogAerodroma,int IDDolaznogAerodroma, int IDLetelica,[FromBody] Let letovi)
    {
        try
        {
            //Provera destinacija
            var Dolet = await Context.Aerodromi.FindAsync(IDPolaznogAerodroma);
            var Odlet = await Context.Aerodromi.FindAsync(IDDolaznogAerodroma);

            if(Dolet==null || Odlet == null)
            {
                return NotFound("Neki ili odredisni ili dolazni aerodrom ne postoji");
            }
            //Provera samog aviona
            var Avion = await Context.Letelice.FindAsync(IDLetelica);

            if (Avion == null)
            {
                return NotFound("ID aviona ne postoji!");
            }

            if (letovi.BrojPutnika > Avion.BrojPutnika)
            {
                return BadRequest("Premasen broj putnika za ovaj let");
            }

            letovi.PolazniAerodrom=Dolet;
            letovi.OdredisniAerodrom=Odlet;
            letovi.Letelica=Avion;

            await Context.Letovi.AddAsync(letovi);
            await Context.SaveChangesAsync();
            return Ok(letovi);
        }catch(Exception ex)
        {
            return StatusCode(500, "Greska "+ ex.Message);
        }
    }

    //Pronalaženje informacija o letu sa podacima o aerodromima i letelici na osnovu aerodroma sa kog je poletela.
    [HttpGet("LetInfo")]
    public async Task<ActionResult> LetInfo(int IDPolaznogAerodroma)
    {
        try
        {
            var polazniAerodrom = await Context.Aerodromi.FindAsync(IDPolaznogAerodroma);
 
            //provera da li postoji polazni aerodrom
            if (polazniAerodrom == null)
            {
                return NotFound("Nije nadjen polazni aerodrom.");
            }

            var letovi = await Context.Letovi
            .Where(p=> p.PolazniAerodrom==polazniAerodrom )
            .Select(p=> new
            {
                LetID=p.ID,
                p.BrojPutnika,
                p.DatumPoletanja,
                p.DatumSletanja,
                p.Naziv,
                PolazniAerodrom = new
                {
                    PolazniAerodormID = p.PolazniAerodrom.ID,
                    p.PolazniAerodrom.Naziv,
                    p.PolazniAerodrom.Kod,
                    p.PolazniAerodrom.Lokacija,
                    p.PolazniAerodrom.KapacitetPutnika,
                    p.PolazniAerodrom.DolazniLetovi,
                    p.PolazniAerodrom.OdlazniLetovi,
                },
                OdredisniAerodrom = new
                {
                    OdredistniAerodromId = p.OdredisniAerodrom.ID,
                    p.OdredisniAerodrom.Naziv,
                    p.OdredisniAerodrom.Kod,
                    p.OdredisniAerodrom.Lokacija,
                    p.OdredisniAerodrom.KapacitetPutnika,
                    p.OdredisniAerodrom.DolazniLetovi,
                    p.OdredisniAerodrom.OdlazniLetovi,
                },
                
                Letelica = new
                {
                    BrojLetelice = p.Letelica.ID,
                    p.Letelica.Naziv,
                    p.Letelica.BrojClanaPosade,
                    p.Letelica.BrojMotora,
                    KapacitetLetelice= p.Letelica.BrojPutnika
                }
                
            }).ToListAsync();

            //cista provera
            if (letovi.Count() == 0)
            {
                return NotFound("Nisu nadjeni letovi!");
            }
            

            return Ok(letovi);

            
        }catch(Exception ex)
        {
            return StatusCode(500, "Greska: " + ex.Message);
        }
    }
}