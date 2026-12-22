namespace Akvarijum_zadatak.Controllers;

[ApiController]
[Route("[controller]")]
public class RezervoarController : Controller
{
    public DbbContext context;
    public RezervoarController(DbbContext Context)
    {
        context=Context;
    }
}