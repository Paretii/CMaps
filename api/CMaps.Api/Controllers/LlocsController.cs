using CMaps.Api.Dtos;
using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   
public class LlocsController(
    LlocService llocs, RessenyaService ressenyes, UsuariService usuaris) : ControllerBase
{
    [HttpGet]
    public ActionResult<Pagina<LlocResumDTO>> Llistat(
        int? idZona, string? cerca, Enums.TipusLloc? tipus,
        int pagina = 1, int mida = 20)
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        var (elements, total) = llocs.Llistat(idZona, cerca, tipus, pagina, mida);
        return new Pagina<LlocResumDTO>(pagina, mida, total,
            elements.Select(Mapejador.ALlocResum).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<LlocDetallDTO> Detall(int id)
    {
        try
        {
            return Mapejador.ALlocDetall(llocs.Detall(id), llocs.PuntuacioMitjana(id));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    [HttpGet("{id}/ressenyes")]
    public ActionResult<Pagina<RessenyaDTO>> Ressenyes(
        int id, string? ordre, int pagina = 1, int mida = 20,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari = null)  
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        try
        {
            var (elements, total) = ressenyes.DeLloc(id, ordre, pagina, mida);
            return new Pagina<RessenyaDTO>(pagina, mida, total,
                elements.Select(Mapejador.ARessenya).ToList());
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    [HttpPost("{id}/ressenyes")]
    public ActionResult<RessenyaDTO> Afegir(int id, RessenyaCreateDTO dto,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari)
    {
        if (idUsuari == null || !usuaris.Existeix(idUsuari.Value))
            return Problem("Cal la capçalera X-Usuari-Id amb un usuari existent",
                           statusCode: 401);
        try
        {
            Ressenya r = ressenyes.Afegir(id, idUsuari.Value, new Ressenya
            {
                Neteja = dto.Neteja, Olor = dto.Olor,
                Privacitat = dto.Privacitat, Comentari = dto.Comentari
            });
            return StatusCode(201, Mapejador.ARessenya(r));
        }
        catch (NoTrobatException e)       { return Problem(e.Message, statusCode: 404); }
        catch (ProhibitException e)       { return Problem(e.Message, statusCode: 403); }
        catch (ConflicteException e)      { return Problem(e.Message, statusCode: 409); }
        catch (DadesInvalidesException e) { return Problem(e.Message, statusCode: 400); }
    }
}