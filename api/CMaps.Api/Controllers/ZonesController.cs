using CMaps.Data.Entitats;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   
public class ZonesController(ZonaService zones) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Zona>> Arrels() => zones.Arrels();
}