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

    [HttpPost("DodavanjeRestoranaUGrad")]
    public async Task<ActionResult> DodavanjeRestoranaUGrad(int IDGrada, [FromBody] Restorani restoran)
    {
        
    }

}