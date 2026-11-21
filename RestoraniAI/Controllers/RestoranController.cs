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
    /*
    #### 3. Prikaz restorana za odabrani grad (`GET`)
    - Za prosleđeni `idGrada` vratiti listu svih restorana u tom gradu.
    - **Važno:** Vratiti samo osnovne podatke za svaki restoran: `ID`, `Naziv`, `TipHrane` i `ProsecnaOcena` 
    (koristiti projekciju `.Select(...)` kako ne bi povlačio nepotrebne podatke i izbegao ciklične reference).
    */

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

}