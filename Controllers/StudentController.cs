namespace vezbanje.Controllers;


[Route("[controller]")]
[ApiController]
public class StudentControlers : ControllerBase
{
    public StudentContext Context {get;set;}
    //Konstruktor za .NET ovde on ubacuje pristup bazi (Dependency Injection)
    public StudentControlers(StudentContext context)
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

            return StatusCode(201, $"Student {student.ime} {student.prezime} je dodat sa ID-jem: {student.ID}");
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
