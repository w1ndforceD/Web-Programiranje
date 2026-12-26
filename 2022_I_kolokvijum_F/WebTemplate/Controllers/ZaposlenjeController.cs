namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class ZaposlenjeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public ZaposlenjeController(IspitContext context)
    {
        Context = context;
    }

    //Zapošljavanje kuvara u restoranu, pri čemu treba voditi računa da
    //restoran ima slobodnu poziciju za traženog kuvara
    [HttpPost("ZaposlenjeKuvara/{idKuvara}/{idRestorana}")]
    public async Task<ActionResult> ZaposlenjeKuvara(int idKuvara, int idRestorana,[FromBody] Zaposlenje z)
    {
        try
        {
            //provera da li postoji kuvar sa tim id-jem
            var kuvar = await Context.KuvarTB.FindAsync(idKuvara);
            if (kuvar == null)
            {
                return StatusCode(404, "kuvar ne postoji");
            }

            //provera restorana
            var restoran = await Context.RestoranTB.FindAsync(idRestorana);
            if(restoran == null)
            {
                return StatusCode(404, "restoran ne postoji u bazi");
            }

            //Provera koliko kuvara ima
            int BrojTrenutnihKuvara = await Context.ZaposlenjeTB
            .Where(p=> p.restoran!.ID==restoran.ID)
            .CountAsync();

            //Provre da se ne premasi cifra dozvoljenih kuvara
            if (BrojTrenutnihKuvara >= restoran.maksimalanBrKuvara)
            {
                return StatusCode(409, "Nemoguce je zaposliti kuvara jer resoranu nije potrebno");
            }

            z.kuvar=kuvar;
            z.restoran=restoran;

            await Context.ZaposlenjeTB.AddAsync(z);
            await Context.SaveChangesAsync();

            return Ok(z);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    

}
