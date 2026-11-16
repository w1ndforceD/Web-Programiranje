namespace Fakultet.Controllers;

[Route("Controllers")]
[ApiController]
public class PredmetControllers : Controller
{
    public FakultetContext Context {get;set;} // DbContext kao i guess

    public PredmetControllers(FakultetContext context)
    {
        Context = context;
    }

    // ovde pisem [Http] zahteve 
}