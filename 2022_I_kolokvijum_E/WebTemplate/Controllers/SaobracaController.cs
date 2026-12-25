namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class SaobracaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public SaobracaController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje relacije na kojoj je voz saobraćao u bazu podataka, sa svim
    //neophodnim informacijama

    [HttpPost("DodajLiniju/{idPolaznogGrada}/{idOdredisnogGrada}/{idVoza}")]
    public async Task<ActionResult> DodajLiniju([FromBody] Saobraca s, int idPolaznogGrada, int idOdredisnogGrada, int idVoza)
    {
        try
        {
            //provera gradova
            var polazniGrad= await Context.GradoviTB.FindAsync(idPolaznogGrada);
            if (polazniGrad == null)
            {
                return StatusCode(404, "Polazni grad nije nadjen");
            }

            var odredisnogGrada = await Context.GradoviTB.FindAsync(idOdredisnogGrada);
            if (odredisnogGrada == null)
            {
                return StatusCode(404, "Odredisni grad nije pronadjen");
            }

            //Mozda nepotrebna provera da li ne ide u isti grad voz
            if (idOdredisnogGrada == idPolaznogGrada)
            {
                return StatusCode(409, "Polazi grad i odredisni grad se poklapaju!");
            }

            //provera da li voz postoji
            var voz = await Context.VozoviTB.FindAsync(idVoza);
            if(voz == null)
            {
                return StatusCode(404, "Voz nije pronadjen");
            }

            // ovo zahteva tekst zadatka
            if (s.brojPutnika > voz.maxKapacitetPutnika)
            {
                return StatusCode(400, "Premaseno kapacitet voza");
            }

            //prosledjivanje
            s.PolazniGrad=polazniGrad;
            s.OdredisniGrad=odredisnogGrada;
            s.voz=voz;

            await Context.SaobracaTB.AddAsync(s);
            await Context.SaveChangesAsync();
            
            return StatusCode(201, $"Uspesno dodata linije od {s.PolazniGrad.naziv} do {s.OdredisniGrad.naziv}");
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
