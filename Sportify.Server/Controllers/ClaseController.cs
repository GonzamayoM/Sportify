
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
         var clases= _classRepo.ClasesCronogramaActivas();
        var claseincompatibles = clases.FirstOrDefault(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId);
        if (claseincompatibles != null)
        {
            return BadRequest(new { message = "El profesor ya tiene una clase asignada en ese horario" });
        }
         _classRepo.AgregarClaseCronograma(claseCronograma);
        return Ok(new { message = "Clase creada exitosamente" });
    }

    [HttpDelete("eliminar/{id}")]
    public IActionResult EliminarClase(int id)
    {
        ClaseCronograma clase = _classRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { message = "No se encontró la clase a eliminar." });
        }
        _classRepo.EliminarClase(id);
        return Ok(new { message = "Clase eliminada exitosamente" });
    }

    [HttpPut("editar")]
    public IActionResult EditarClaseCronograma([FromBody] ClaseCronograma claseCronograma)
    {
         var clases= _classRepo.ClasesActivas();
        var claseincompatibles = clases.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1)||(claseincompatibles != null && claseincompatibles.Id != claseCronograma.Id))
        {
            return BadRequest(new { message = "El profesor ya tiene una clase asignada en ese horario" });
        }
        _classRepo.EditarClaseCronograma(claseCronograma);
        return Ok(new { message = "Clase editada exitosamente" });
    }
    [HttpPut("cancelar/{id}")]
    public IActionResult CancelarClase(int id)
    {
           var clase= _classRepo.ObtenerClaseRealPorId(id);
           if (clase == null)           {
               return NotFound(new { message = "No se encontró la clase a cancelar." });
           }
         _classRepo.CancelarClaseReal(clase);
        return Ok(new { message = "Clase cancelada exitosamente" });
    }
    public IActionResult EditarClaseReal([FromBody] ClaseReal claseReal)
    {
        var clases= _classRepo.ClasesRealesActivas();
        var claseincompatibles = clases.Where(c => c.Dia == claseReal.Dia && c.Hora == claseReal.Hora && c.UsuarioId == claseReal.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1)||(claseincompatibles != null && claseincompatibles.Id != claseReal.Id))
        {
            return BadRequest(new { message = "El profesor ya tiene una clase asignada en ese horario" });
        }
        _classRepo.EditarClaseReal(claseReal);
        return Ok(new { message = "Clase editada exitosamente" });
    }

}