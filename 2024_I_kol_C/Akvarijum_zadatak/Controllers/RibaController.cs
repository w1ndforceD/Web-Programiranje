namespace Akvarijum_zadatak.Controllers;

[ApiController]
[Route("[controller]")]
public class RibaController : Controller
{
    public DbbContext context;

    public RibaController(DbbContext Context)
    {
        context=Context;
    }

    
}