
using Sportify.Server.Enums;
namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class EnumController : ControllerBase
{
    [HttpGet("getDias")]
    public IActionResults<List<Dia>> GetDias()
    {
        List<Dia> dias = Dia.GetValues(typeof(Dia)).Cast<Dia>().ToList();
        return Ok(dias);
    }

    [HttpGet("getActividades")]
    public IActionResults<List<Actividad>> GetActividades()
    {
        var actividades = Enum.GetValues(typeof(Actividad)).Cast<Actividad>().ToList();
        return Ok(actividades);
    }
}