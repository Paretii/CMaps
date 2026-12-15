using CMaps.Api.Dtos;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   
public class UsuarisController(UsuariService usuaris) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<UsuariDTO>> Llistat() =>
        usuaris.Llistat().Select(Mapejador.AUsuari).ToList();
}