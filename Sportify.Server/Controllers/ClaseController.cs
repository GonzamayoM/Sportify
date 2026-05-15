
using Sportify.Server.Context;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{
    private readonly ClassRepo _classRepo;

    // Inyecta los servicios en el constructor (segun gonza)
    public ClaseController( ClassRepo classRepo)
    {
        _classRepo = classRepo;
    }

    [HttpPost("crear")]
    public IActionResult CrearClase([FromBody] ClaseCronograma claseCronograma)
    {
         var clases= _classRepo.ClasesActivas();
        var claseincompatibles = clases.FirstOrDefault(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId);
        if (claseincompatibles != null)
        {
            return BadRequest("El profesor ya tiene una clase asignada en ese horario");
        }
         _classRepo.AgregarClase(claseCronograma);
        return Ok();
    }

    [HttpDelete("eliminar/{id}")]
    public IActionResult EliminarClase(int id)
    {
        ClaseCronograma clase = _classRepo.ObtenerClasePorId(id);
        if (clase == null)
        {
            return NotFound("No se encontró la clase a eliminar.");
        }
        _classRepo.EliminarClase(id);
        return Ok();
    }

    [HttpPut("editar")]
    public IActionResult EditarClase([FromBody] ClaseCronograma claseCronograma)
    {
        _classRepo.EditarClaseReal(claseCronograma);
        return Ok();
    }
    public IActionResult CancelarClase(int id)
    {
           var clase= _classRepo.ObtenerClaseRealPorId(id);
           if (clase == null)           {
               return NotFound("No se encontró la clase a cancelar.");
           }
         _classRepo.CancelarClaseReal(clase);
        return Ok();
    }

}