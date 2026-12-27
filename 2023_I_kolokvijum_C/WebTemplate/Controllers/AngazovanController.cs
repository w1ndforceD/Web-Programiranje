using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AngazovanController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AngazovanController(IspitContext context)
    {
        Context = context;
    }
    
    // Dodavanje podatka o novom angažovanju zaposlenog u ustanovi
    [HttpPost("Angazuj/{idZaposleni}/{idUstanova}")]
    public async Task<ActionResult> Angazuj([FromBody] Angazovan a, int idZaposleni, int idUstanova)
    {
        try
        {
            //provera da li zaposleni postoji
            var zaposleni = await Context.ZaposleniTB.FindAsync(idZaposleni);
            if (zaposleni == null)
            {
                return StatusCode(404, "Zaposleni nije nadjen ili ne postoji");
            }

            //provera da li ustanova postoji
            var ustanova = await Context.UstanovaTB.FindAsync(idUstanova);
            if (ustanova == null)
            {
                return StatusCode(404, "Ustanova nije nadjena ili ne postoji");
            }

            a.zaposleni=zaposleni;
            a.ustanova=ustanova;

            await Context.AngazovaniTB.AddAsync(a);
            await Context.SaveChangesAsync();

            return Ok(a);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // Izmenu angažovanja zaposlenog u jednoj od ustanova u kojoj radi TREBA SE IZMENI SVE OVDE [FromBody]
    [HttpPut("IzmenaAngazovanjaZaposlenog/{idAngazovanja}/{idNoveUstanove}")]
    public async Task<ActionResult> IzmenaAngazovanjaZaposlenog([FromBody] Angazovan a, int idAngazovanja, int idNoveUstanove)
    {
        try
        {
            if (a == null)
            {
                return StatusCode(400, "Nedovoljno podataka");
            }

            var angazman = await Context.AngazovaniTB.FindAsync(idAngazovanja);
            if (angazman == null)
            {
                return StatusCode(404, "Angazovanje nije pronadjeno");
            }

            var novaUstanova = await Context.UstanovaTB.FindAsync(idNoveUstanove);
            if (novaUstanova == null)
            {
                return StatusCode(404, "Nova ustanova nije pronadjena");
            }

            angazman.brojUgovora = a.brojUgovora;
            angazman.datumPotpisivanjeUgovora = a.datumPotpisivanjeUgovora;
            angazman.ustanova = novaUstanova;

            Context.AngazovaniTB.Update(angazman);
            await Context.SaveChangesAsync();

            return Ok(angazman);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Pronalaženje svih zaposlenih koji rade u više od jedne ustanove počevši od dana koji se prosleđuje kao parametar.
    [HttpGet("ZaposleniKojiSuPoceliDaRadeOd/{odDatuma}")]
    public async Task<ActionResult> ZaposleniKojiSuPoceliDaRadeOd(DateTime odDatuma)
    {
        try
        {
          var zaposleni = await Context.ZaposleniTB
            .Where(z => z.angazovan!
                .Where(a => a.datumPotpisivanjeUgovora >= odDatuma)
                .Select(a => a.ustanova!.ID)
                .Distinct()
                .Count() > 1)
            .ToListAsync();
   

            if (zaposleni.Count() == 0)
            {
                return StatusCode(404, "Nema zaposlenih koji ispunjavaju ovaj kriterijum!");
            }

            return Ok(zaposleni);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    //Određivanje ukupnog broja radnih dana koje su svi zaposleni u ustanovi proveli na svojim ranim mestim
    [HttpGet("UkupanBrojRadnihDanaSvihRadnikaUUstanovi")]
    public async Task<ActionResult> UkupanBrojRadnihDanaSvihRadnikaUUstanovi(int idUstanove)
    {
        try
        {
            var datumi = await Context.AngazovaniTB
            .Where(p => p.ustanova!.ID == idUstanove)
            .Select(p=> p.datumPotpisivanjeUgovora)
            .ToListAsync();
            
            int ukupnoDana = datumi.Sum(p=> (DateTime.Now - p).Days);

            return Ok(ukupnoDana);
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
