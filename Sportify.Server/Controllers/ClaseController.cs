
using Sportify.Server.Context;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repository;
using Sportify.Server.Enums;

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
         DayOfWeek? diaObjetivo = ObtenerDayOfWeek(claseCronograma.Dia);
        if (diaObjetivo == null) return BadRequest("El día de la semana no es válido.");
        DateTime hoy = DateTime.Today;
        int añoActual = hoy.Year;
        int mesActual = hoy.Month;
        int ultimoDiaMes = DateTime.DaysInMonth(añoActual, mesActual);
        for (int dia = hoy.Day; dia <= ultimoDiaMes; dia++)
        {
            DateTime fechaEvaluar = new DateTime(añoActual, mesActual, dia);
            if (fechaEvaluar.DayOfWeek == diaObjetivo.Value)
            {
                DateTime fechaYHoraClase = new DateTime(añoActual, mesActual, dia, claseCronograma.Hora.Hour, claseCronograma.Hora.Minute, 0);
                ClaseReal nuevaClase = new ClaseReal(claseCronograma.NombreActividad,claseCronograma.Descripcion,claseCronograma.Precio,claseCronograma.Cupo,claseCronograma.UsuarioId,fechaYHoraClase);
                AgregarClaseReal(nuevaClase);
            }
        }
        return Ok(new { message = "Clase creada exitosamente" });
    }
    [HttpGet("{id}")]
    public IActionResult ObtenerClaseCronograma(int id)
    {
        var clase = _classRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { message = "No se encontró la clase." });
        }
        return Ok(clase);
    }

    [HttpDelete("eliminar/{id}")]
    public IActionResult EliminarClase(int id)
    {
        ClaseCronograma clase = _classRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { message = "No se encontró la clase a eliminar." });
        }
        _classRepo.EliminarClaseCronograma(id);
        return Ok(new { message = "Clase eliminada exitosamente" });
    }

    [HttpPut("editar")]
    public IActionResult EditarClaseCronograma([FromBody] ClaseCronograma claseCronograma)
    {
         var clases= _classRepo.ClasesCronogramaActivas();
        var claseincompatibles = clases.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1 )||(claseincompatibles != null && claseincompatibles.Count() > 0 && claseincompatibles.First().Id != claseCronograma.Id))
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
        var claseincompatibles = clases.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1)||(claseincompatibles != null && claseincompatibles.First().Id != claseReal.Id))
        {
            return BadRequest(new { message = "El profesor ya tiene una clase asignada en ese horario" });
        }
        _classRepo.EditarClaseReal(claseReal);
        return Ok(new { message = "Clase editada exitosamente" });
    }
    private DayOfWeek? ObtenerDayOfWeek(Dia dia)
    {
        
    if (dia==Dia.domingo){ return DayOfWeek.Sunday;}
    if (dia==Dia.lunes) {return DayOfWeek.Monday;}
    if (dia==Dia.martes) return DayOfWeek.Tuesday;
    if (dia==Dia.miercoles) return DayOfWeek.Wednesday;
    if (dia==Dia.jueves) return DayOfWeek.Thursday;
    if (dia==Dia.viernes) return DayOfWeek.Friday;
    if (dia==Dia.sabado) return DayOfWeek.Saturday;
    return null;
        
    }
    private IActionResult AgregarClaseReal( ClaseReal claseReal)
    {
        List<ClaseReal> ClasesActivas= _classRepo.ClasesRealesActivas();
        var claseincompatibles = ClasesActivas.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
        if (claseincompatibles == null || claseincompatibles.Count() == 0)
        {
            _classRepo.AgregarClaseReal(claseReal);
            return Ok(new { message = "Clase creada exitosamente" });
        }
        return BadRequest(new { message = "El profesor ya tiene una clase asignada en ese horario" });
    }
}