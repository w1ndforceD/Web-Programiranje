namespace Akvarijum_zadatak.Controllers;
[ApiController]
[Route("[controller]")]
public class AkvarijumController : Controller
{
    public DbbContext context;
    public AkvarijumController (DbbContext Context)
    {
        context=Context;
    }
    
}