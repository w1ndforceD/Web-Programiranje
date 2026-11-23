namespace Kolokvijum_Aerodromi.Controllers;

[Route("[controller]")]
[ApiController]
public class LetelicaController : ControllerBase
{
    public DBContext Context {get;set;}

    public LetelicaController(DBContext context)
    {
        Context=context;
    }

    //Dodavanje letelice u bazu podataka.
    [HttpPost("DodavanjeLetelice")]
    public async Task<ActionResult> DodavanjeLetelice([FromBody] Letelica letelica)
    {
        try
        {
            await Context.Letelice.AddAsync(letelica);
            await Context.SaveChangesAsync();

            return Ok(letelica);
        }catch(Exception ex)
        {
            return StatusCode(500, "Greska: "+ex.Message);
        }
    }

    [HttpGet("ProsecanLetIzmedjuDvaAerodroma/{IDPolaznogAerodroma}/{IDDolaznogAerodroma}")]
    public async Task<ActionResult> ProsecanLetIzmedjuDvaAerodroma(int IDPolaznogAerodroma, int IDDolaznogAerodroma)
    {
        try
        {
            var PolazniAerodorm= await Context.Aerodromi.FindAsync(IDPolaznogAerodroma);
            var DolazniAerodrom= await Context.Aerodromi.FindAsync(IDDolaznogAerodroma);

            //Cisto provera
            if(PolazniAerodorm==null || DolazniAerodrom == null)
            {
                return NotFound("Pogresno unesen ID aerodroma");
            }

            var OdredjeniLetovi = await Context.Letovi.Where(p=> p.PolazniAerodrom==PolazniAerodorm && p.OdredisniAerodrom==DolazniAerodrom).Select(p=> new
            {
                p.DatumPoletanja,
                p.DatumSletanja
            }).ToListAsync();

            if (OdredjeniLetovi.Count() == 0)
            {
                return NotFound("Nijedan let se ne odvija na toj relaciji, pa stim ne mozemo da nadjemo prosecno vreme leta.");
            }

            double prosecnoVreme=0.0;
            int ukupnoLetova=OdredjeniLetovi.Count;
            TimeSpan prosecnoVremee=TimeSpan.Zero;
            for (int i = 0; i < ukupnoLetova; i++){
                prosecnoVremee+= OdredjeniLetovi[i].DatumSletanja-OdredjeniLetovi[i].DatumPoletanja;
            }
            prosecnoVreme= (prosecnoVremee.TotalHours)/ukupnoLetova;
            return Ok(prosecnoVreme);

        }catch(Exception ex)
        {
            return StatusCode(500, "Greska: " + ex.Message);
        }
    }
}