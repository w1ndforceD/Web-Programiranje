namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AlbumController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AlbumController(IspitContext context)
    {
        Context = context;
    }
    //Dodavanje albuma i svih neophodnih podataka za njegov upis u bazu podataka
    [HttpPost("DodavanjeAlbuma/{idAutora}/{idNumere}")]
    public async Task<ActionResult> DodavanjeAlbuma([FromBody] Alubum a, int idAutora, int idNumere)
    {
        try
        {
            //Provera da li autor postoji
            var autor = await Context.AutoriTB.FindAsync(idAutora);
            if(autor == null)
            {
                return StatusCode(404, "Autor nije pronadjen ili ne postoji");
            }

            //Provera da li numera postoji
            var numera = await Context.NumereTB.FindAsync(idNumere);
            if(numera == null)
            {
                return StatusCode(404, "Numera nije pronadjena ili ne postoji");
            }

           
            if (a.numere == null) // tehnicki moze a.numere.Count ali postoji problem da ce baci NullRefence pre nego sto udje u if
            {
                a.numere = new List<Numera>();
            }
            

            //provera da li postoji vec album sa ovim nazivom (ako postoji on ce samo da dopise tom albumu numeru)
            var daLiPostoji = await Context.AlbumiTB
            .Where(p=> p.naziv == a.naziv)
            .FirstOrDefaultAsync();

            a.numere.Add(numera);
            a.autor=autor;

            if(daLiPostoji == null)
            {
                await Context.AlbumiTB.AddAsync(a);
            }
            else
            {
                numera.album=daLiPostoji;
            }
            
            
            await Context.SaveChangesAsync();
            return Ok(a);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
