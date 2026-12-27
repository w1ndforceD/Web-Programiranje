namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentController : ControllerBase
{
    public IspitContext Context { get; set; }

    public StudentController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje studenta
    [HttpPost("DodajStudenta")]
    public async Task<ActionResult> DodajStudenta([FromBody] Student s)
    {
        try
        {
            if(s == null)
            {
                return StatusCode(400, "Prosledjeni podaci za studenta su prazni");
            }

            await Context.StudentiTB.AddAsync(s);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Uspesno dodat student sa imenom {s.ime}");
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Izmenu podataka studenta, prilikom koje je nemoguće promeniti samo broj indeksa.
    [HttpPut("IzmeniStudenta/{idStudenta}/{ime}/{prezime}/{godinaRodjenja}/{predhodnaSkola}/{idUpisa}")]//Odlucio sam se ovako a ne frombody da nema mogucnost da se izmeni br indeksa
    public async Task<ActionResult> IzmeniStudenta(int idStudenta,string ime, string prezime, int godinaRodjenja, string predhodnaSkola, int idUpisa)
    {
        try
        {
            //provera da li student postoji
            var student = await Context.StudentiTB.FindAsync(idStudenta);
            if (student == null)
            {
                return StatusCode(404, "Student za izmenu nije nadjen ili ne postoji");
            }

            //provera smera koji zelimo da dodelimo da li postoji
            var upis = await Context.UpisiTB.FindAsync(idUpisa);
            if (upis == null)
            {
                return StatusCode(404, "Upis sa tim smerom nije nadjen");
            }

            student.ime=ime;
            student.prezime=prezime;
            student.godinaRodjenja=godinaRodjenja;
            student.predhodnoZavrsenaSkola=predhodnaSkola;
            
            if(student.Upisi == null)
            {
                student.Upisi = new List<Upis>(); // ako se nikada nije upisao, ovo mu je prvi upis i mora new
            }

            student.Upisi.Add(upis);

            Context.StudentiTB.Update(student);
            await Context.SaveChangesAsync();

            return Ok(student);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
