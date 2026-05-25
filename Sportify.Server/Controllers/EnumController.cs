
using Sportify.Server.Enums;
using Sportify.Server.Context;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repository;
namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class EnumController : ControllerBase
{
    [HttpGet("getDias")]
    public ActionResult<List<Dia>> GetDias()
    {
        var dias = Enum.GetNames(typeof(Dia)).ToList();
        return Ok(dias);
    }

    [HttpGet("getActividades")]
    public ActionResult<List<Actividad>> GetActividades()
    {
        var actividades = Enum.GetNames(typeof(Actividad)).ToList();
        return Ok(actividades);
    }
}