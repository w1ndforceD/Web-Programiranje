namespace RestoraniAI.Controllers;

[ApiController]
[Route("[controller]")]
public class RestoranController : ControllerBase
{
    public RestoranContext Context {get;set;}
    
    public RestoranController (RestoranContext context)
    {
        Context= context;
    }

    [HttpPost("DodavanjeRestoranaUGrad/{IDGrada}")]
    public async Task<ActionResult> DodavanjeRestoranaUGrad(int IDGrada, [FromBody] Restorani restoran)
    {
        try
        {
            //Prvo nadjem da li grad uopste postoji
            var grad = await Context.Gradovi.FindAsync(IDGrada);

            //proveravam da li se na to mesto uopste nalazi grad
            if (grad == null)
            {
                return NotFound($"Uneliste ID ({IDGrada}) nepostojeceg grad.");
            }
            else
            {
                //Posto smo nasli prenesemo paramater samo
                restoran.grad=grad;

                //Settujemo vrednosti koje nam kaze zadatak
                restoran.ZbirOcena=0;
                restoran.BrojOcena=0;

                //Nakon ovog svega sacuvamo u bazu
                await Context.Restorani.AddAsync(restoran);
                await Context.SaveChangesAsync();

                //Vracamo odgovor requstu
                return Ok(restoran);
            }   
        }catch(Exception ex)
        {
            return StatusCode(500, "Desila se greska sa bazom " + ex.Message);
        }
    }
 
    [HttpGet("PrikazRestoranaZaGrad/{IDGrada}")]
    public async Task<ActionResult> PrikazRestoranaZaGrad(int IDGrada)
    {
        try
        {
            //Provera da li grad uposte postoji
            var grad = await Context.Gradovi.FindAsync(IDGrada);

            //Provera postojanja grada
            if (grad == null)
            {
                return NotFound($"Grad sa ID ({IDGrada}) nije pronadjen.");
            }
            else
            {
                //proveravamo da li sada grad postoji u tabeli Restorani (Malo vise ugnjezden upit)
                var restorani = await Context.Restorani.Where(p => p.grad==grad)
                .Select(r => new
                {
                   r.Naziv,
                   r.BrojOcena,
                   r.ProsecnaOcena,
                   r.TipHrane,
                   r.ZbirOcena 
                }).ToListAsync();

                //Proveravamo da li je promenjiva restorani ima bilo koga u njemu da vidimo da li nesto moze da vrati
                if (restorani.Count() == 0)
                {
                    return NotFound($"Ni jedan restoran se ne nalazi u {grad.Naziv}");
                }
                else
                {
                    return Ok(restorani);
                }

            }
        }catch(Exception ex)
        {
            return StatusCode(500, "Problem sa bazom: "+ ex.Message);
        }
    }

    [HttpPut("OcenjivanjeRestorana/{IDRestorana}/{DataOcena}")]
    public async Task<ActionResult> OcenjivanjeRestorana(int IDRestorana, int DataOcena)
    {
        //Provera ocene
        if(DataOcena>5 || DataOcena < 1)
        {
            return BadRequest("Pogresno unesena ocena.");
        }
        
        try
        {
            var restoran = await Context.Restorani.FindAsync(IDRestorana);
            //provera da li restoran postoji u bazi
            if (restoran == null){
                return NotFound($"Restoran sa id-jem: {IDRestorana} ne postoji!");
            }
            else{
                restoran.BrojOcena++;
                restoran.ZbirOcena+=DataOcena;
                
                await Context.SaveChangesAsync();

                return Ok(restoran.ProsecnaOcena);
            }
        }catch(Exception ex)
        {
            return StatusCode(500,"Greska sa bazom "+ ex.Message);
        }
    }

    /*#### 5. Pretraga restorana po minimalnoj oceni (`GET`)
    - Za prosleđeni `idGrada` i `minOcena`, vratiti sve restorane iz tog grada čija je prosečna ocena veća 
    ili jednaka od tražene vrednosti.
    - Pretragu izvršiti na nivou baze podataka.*/

    [HttpGet("PretragaRestorana/{idGrada}/{minOcena}")]
    public async Task<ActionResult> PretragaRestorana(int idGrada, int minOcena)
    {
        if (minOcena < 1)
        {
            return BadRequest($"Uneli ste pogresnu skalu za ocenu {minOcena}");
        }
        try
        {
            //Provera da li grad postoji pre nego sto budemo trazili iz njega restorane
            var grad = await Context.Gradovi.FindAsync(idGrada);
            if (grad == null)
            {
                return NotFound($"Grad sa ovim id {idGrada}, nije pronadjen.");
            }
            else
            {
                // za [NotMapped] stvari koje ne cuvamo u bazi, ne mogu direktno da izvacim nesto direktno vec ponovo racunam rucno
                // znaci NE ovako: var restorani = await Context.Restorani.Where(p => p.grad==grad && p.ProsecnaOcena>=minOcena).ToListAsync();
                var restorani = await Context.Restorani.Where(p => p.grad.ID == idGrada && p.BrojOcena > 0 && (p.ZbirOcena / p.BrojOcena) >= minOcena).ToListAsync();

                //provera da li postoji neki restoran u tom gradu da zadovoljava uslov
                if (restorani.Count() == 0)
                {
                    return NotFound("Ne postoji nijedan restoran koji zadovoljava kriterijum!");
                }
                else
                {
                    return Ok(restorani);
                }  
            }
             
        }
        catch(Exception ex)
        {
            return StatusCode(500, "Greska sa bazon: "+ ex.Message);
        }
    }
}