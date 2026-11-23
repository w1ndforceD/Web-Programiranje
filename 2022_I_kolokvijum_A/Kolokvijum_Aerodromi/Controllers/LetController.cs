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
}