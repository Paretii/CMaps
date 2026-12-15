using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // → /api/funcionalitats
public class FuncionalitatsController : ControllerBase
{
    [HttpGet]
    public ActionResult Get() => Ok(new
    {
        zones = false, vots = false, denuncies = false, geo = false, auth = false
    });
}