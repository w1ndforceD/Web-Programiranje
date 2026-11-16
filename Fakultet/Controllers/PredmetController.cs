namespace Fakultet.Controllers;

public class PredmetControllers : Controller
{
    public FakultetContext context {get;set;}
    public PredmetControllers(PredmetControllers Context)
    {
        Context=context;
    }
}