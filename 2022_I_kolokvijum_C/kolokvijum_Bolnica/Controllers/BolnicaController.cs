namespace kolokvijum_Bolnica.Controllers;

[ApiController]
[Route("[controller]")]

public class BolnicaController : ControllerBase
{
    public DbbContext context {get;set;}

    public BolnicaController(DbbContext Context)
    {
        Context=context;
    }

    


}
