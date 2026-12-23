namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RacunController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RacunController(IspitContext context)
    {
        Context = context;
    }
    
}
