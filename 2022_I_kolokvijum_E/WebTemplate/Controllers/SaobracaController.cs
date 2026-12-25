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

    //Računanje ukupne zarade koju je voz imao na relaciji.
    [HttpGet("UkupnaZarada/{idPolaznogGrada}/{idOdredisnogGrada}/{idVoza}")]
    public async Task<ActionResult> UkupnaZarada(int idPolaznogGrada, int idOdredisnogGrada, int idVoza)
    {
        try
        {
          

            //provera da li gradovi postoje
            var PolazniGrad = await Context.GradoviTB.FindAsync(idPolaznogGrada);
            if (PolazniGrad == null)
            {
                return StatusCode(404, "Polazni grad ne postoji");
            }

            var OdredisniGrad = await Context.GradoviTB.FindAsync(idOdredisnogGrada);
            if (OdredisniGrad == null)
            {
                return StatusCode(404, "Odredisni grad ne postoji");
            }

            //provera da li voz sa tim ID-jem postoji
            var voz = await Context.VozoviTB.FindAsync(idVoza);
            if (voz == null)
            {
                return StatusCode(404, "Voz sa tim id-jem ne postoji");
            }
            var linije = await Context.SaobracaTB
                .Where(p => p.PolazniGrad.ID == idPolaznogGrada && p.OdredisniGrad.ID == idOdredisnogGrada && p.voz.ID == idVoza)
                .ToListAsync();

            if (linije.Count == 0)
                return NotFound();

            decimal ukupnaZarada = linije.Sum(l => l.brojPutnika * l.cenaKarte);
            
            return Ok(ukupnaZarada);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
