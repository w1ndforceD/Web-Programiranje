namespace vezbanje.Controllers;


[Route("[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    public StudentContext Context {get;set;}
    //Konstruktor za .NET ovde on ubacuje pristup bazi (Dependency Injection)
    public StudentController(StudentContext context)
    {
        Context=context;
    }

    //Upis studenata u bazu (Ona POST metoda)
    [HttpPost("DodajStudenta")]
    public async Task<ActionResult> Dodaj([FromBody] Student student)
    {
        try
        {
            // kazemo bazi dodaj novog studenta u tabelu Studenti
            await Context.Studenti.AddAsync(student);

            //sacuvaj sve promene na disk u SQLite
            await Context.SaveChangesAsync();

            //Vracamo HTTP status 201 (Created) i poruku sa ID-jem koji je baza sama dodelia

            return StatusCode(201, $"Student {student.brojIndeksa} {student.ime} {student.prezime} je dodat sa ID-jem: {student.ID}");
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    // Preuzimanje svih ona GET metoda
    [HttpGet("PreuzmiStudente")]
    public async Task<ActionResult> Preuzmi()
    {
        try
        {
            var studenti = await Context.Studenti.ToListAsync();
            return Ok(studenti);
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    //Pretraga po proseku sa GET filterom
    [HttpGet("PretraziPoProseku/{minProsek}")]
    public async Task<ActionResult> PretraziPoProseku(double minProsek)
    {
        try
        {
            //Pravilo .Where() se izvrsava direktno u SQL bazi podataka, ne vucimeo sve u memoriju
            if(minProsek<6.0 || minProsek > 10.0)
            {
                return BadRequest($"Nemoguce unesen prosek {minProsek}");
            }
            var studenti = await Context.Studenti.Where(s => s.prosek >= minProsek).ToListAsync();
            //kao SELECT * FROM Studenti WHERE prosek >= 8.5 npr

            //Ako je lista prazna, vracam poruku da niko nemo toliki prosek
            if (studenti.Count == 0)
            {
                return BadRequest($"Nijedan student nema prosek veci ili jednak{minProsek}");
            }
            else
            {
                return Ok(studenti);
            }
        }catch(Exception e)
        {
            return BadRequest("Sjebao sam bazu namerno" + e.Message);
        }
    }

}
