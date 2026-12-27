namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class UpisController : ControllerBase
{
    public IspitContext Context { get; set; }

    public UpisController(IspitContext context)
    {
        Context = context;
    }
    
    //Upisivanje studenta na smer sa svim potrebnim podacima.(ja sam nazvao upis)
    [HttpPost("DodajUpis/{idStudenta}/{idFakulteta}")]
    public async Task<ActionResult> DodajUpis([FromBody] Upis u, int idStudenta, int idFakulteta)
    {
        try
        {
            //provera da li postoji student
            var student = await Context.StudentiTB.FindAsync(idStudenta);
            if(student == null)
            {
                return StatusCode(404, "Student nije nadjen ili ne postoji");
            }

            //provera da li postoji fakultet
            var fakultet = await Context.FakultetiTB.FindAsync(idFakulteta);
            if(fakultet == null)
            {
                return StatusCode(404, "Fakultet nije nadjen ili ne postoji");
            }

            u.student=student;
            u.fakultet=fakultet;

            await Context.UpisiTB.AddAsync(u);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno studet sa id={idStudenta} je upisan na fakultet sa id={idFakulteta}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronalaženje svih studenata koji su određeni smer (koji se šalje putem
    //parametra) upisali u periodu od dva datuma koji se takođe šalju kao parametri
    [HttpGet("PronadjiStudenteKojiSuUpisaliSmerOdDo/{imeSmera}/{odDatuma}/{doDatuma}")]
    public async Task<ActionResult> PronadjiStudenteKojiSuUpisaliSmerOdDo(string imeSmera, DateTime odDatuma, DateTime doDatuma)
    {
        try
        {
            var studenti = await Context.UpisiTB
            .Where(p=>p.naziv==imeSmera && p.datumUpisivanja>=odDatuma && p.datumUpisivanja<=doDatuma)
            .Select(p=> new
            {
                p.student
            })
            .ToListAsync();
            
            if(studenti.Count()==0)
            {
                return StatusCode(404, "Nema studenata koji ispunjavaju kriterijum");
            }

            return Ok(studenti);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronalaženje prosečnog broja ESPB bodova koji su svi studenti smera koji
    //se prosleđuje kao parametar imali prilikom upisa smera.
    [HttpGet("ProsekESPBPriUpisuUSmer/{imeSmera}")]
    public async Task<ActionResult> ProsekESPBPriUpisuUSmer(string imeSmera)
    {
        try
        {
            decimal prosekESPB = await Context.UpisiTB
            .Where(p=> p.naziv==imeSmera)
            .AverageAsync(p=> (decimal)p.ESPBkadaJeUpsao);

            //ako ne nadje prosekESPB greska ce da ode u catch

            return Ok($"Prosek za smer {imeSmera}, iznosi {prosekESPB}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

}
