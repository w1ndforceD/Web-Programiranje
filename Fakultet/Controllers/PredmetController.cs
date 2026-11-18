namespace Fakultet.Controllers;

[Route("Predmet")]
[ApiController]
public class PredmetControllers : ControllerBase
{
    public FakultetContext Context {get;set;} // DbContext kao i guess

    public PredmetControllers(FakultetContext context)
    {
        Context = context;
    }

    // ovde pisem [Http] zahteve 
    [HttpPost("DodajPredmet")]
    public async Task<ActionResult> DodajPredmet([FromBody] Predmet predmet)
    {
        try
        {
            await Context.predmet.AddAsync(predmet);
            await Context.SaveChangesAsync();
            return StatusCode(201, $"Uspesno unet podatatak {predmet.ID}");
        }catch(Exception ex)
        {
            return StatusCode(500, "Pukla je baza"+ ex.Message);
        }
    }

    [HttpGet("SviPredmeti")]
    public async Task<ActionResult> SviPredmeti()
    {
        try
        {
            var predmeti = await Context.predmet.ToListAsync();
            if (predmeti.Count()==0)
            {
                return BadRequest("Nema predmeta u bazi");
            }
            return Ok(predmeti);
        }catch(Exception ex)
        {
            return StatusCode(500, "Pukla baza"+ ex.Message);
        }
    }

    [HttpGet("PretragaPoSemestru/{semestar}")]
    public async Task<ActionResult> PretragaPoSemestru(int semestar)
    {
        try
        {
            if(semestar>8 || semestar < 1)
            {
                return BadRequest("Lose izabran semestar");
            }

            var predmet = await Context.predmet.Where(s=> semestar==s.semestar).ToListAsync();

            if (predmet.Count == 0)
            {
                return BadRequest("Ili nema predmeta na ovom semestru ili nisu dodati");
            }
            else
            {
                return Ok(predmet);
            }
        }catch(Exception ex)
        {
            return StatusCode(500, "Pukla baza" + ex.Message );
        }
    }
   
    [HttpPut("IzmenaESPB/{IDPredmeta}/{noviESPB}")]
    public async Task<ActionResult> IzmenaESPB(int IDPredmeta, int noviESPB)
    {
        try
        {
            if(noviESPB<1 || noviESPB > 30)
            {
                return BadRequest("Novouneseni ESPB bodovi nisu u odgovarajucem opsegu");
            }
            //"Proveriti da li predmet sa zadatim ID-jem postoji u bazi pre izmene."
            var predmet = await Context.predmet.FindAsync(IDPredmeta);
            if (predmet == null)
            {
                return BadRequest("Ne postoji ovaj predmet sa ovim ID-jem");
            }
            else
            {
                predmet.ESPB=noviESPB;
                await Context.SaveChangesAsync();
                return StatusCode(200, "Sve radi kume");

            }
        }catch(Exception ex)
        {
            return StatusCode(500, "Baza adios" + ex.Message);
        }
    }

    [HttpDelete("BrisanjePredmeta/{IDPredmeta}")]
    public async Task<ActionResult> BrisanjePredmeta(int IDPredmeta)
    {
        try
        {
            var predmett = await Context.predmet.FindAsync(IDPredmeta);
            
            if (predmett == null)
            {
                return NotFound("Uneli ste ID nepostojeceg predmeta");
            }
            else
            {
                Context.predmet.Remove(predmett);

                await Context.SaveChangesAsync();
                return Ok("Sve znas kume");
            }

        }catch(Exception ex)
        {
            return StatusCode(500, "Baza adios" + ex.Message);
        }
    }
}