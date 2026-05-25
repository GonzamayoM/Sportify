using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;
using Sportify.Server.Context;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Enums;
using Sportify.Server.Service;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{
    
    private readonly ClaseRepo _claseRepo;
    private readonly UsuarioRepo _usuariorepo;
    private readonly EmailService _email;

    // Inyecta los servicios en el constructor (segun gonza)
    public ClaseController( ClaseRepo claseRepo, UsuarioRepo usuariorepo,EmailService email)
    {
        _claseRepo = claseRepo;
        _usuariorepo= usuariorepo;
        _email= email;
    }


    [Route("cronograma")]
    [HttpGet]
    public async Task<IActionResult> GetCronogramaSemana([FromQuery] String? actividad, [FromQuery] bool semanal, [FromQuery] bool disponibles)
    {
        try
        {
            return Ok(await _claseRepo.GetClaseCronogramas(actividad,  semanal, disponibles));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500,e.Message);
        }
    }

    // Utilizado para testear
    
    [HttpPost]
    public async Task<IActionResult> CrearClase()
    {
        ClaseCronograma id = _claseRepo.AddUsuario();
        
        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 21, 5, 55, 0),
            Cancelado = false,
            Inscriptos = 5,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            ClaseCronograma = id,
            Precio = 200
        });
        
        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 21, 5, 55, 0),
            Cancelado = false,
            Inscriptos = 20,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            ClaseCronograma = id,
            Precio = 200
        });
        
        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 24, 18, 0, 0),
            Cancelado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            ClaseCronograma = id,
            Precio = 200
        });
        
        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 20, 14, 20, 0),
            Cancelado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            ClaseCronograma = id,
            Precio = 200
        });

        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 25, 18, 00, 0),
            Cancelado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            ClaseCronograma = id,
            Precio = 200
        });


        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 24, 0, 0, 0),
            Cancelado = false,
            UsuarioId = 1,
            NombreActividad = "Pilates",
            ClaseCronograma = id,
            Precio = 200
        });
        
        _claseRepo.crearclasepqelwachindeemiliotardaunabanda(new ClaseReal
        {
            Cupo = 20,
            Fecha = new DateTime(2026, 5, 19, 8, 17, 0),
            Cancelado = false,
            UsuarioId = 1,
            NombreActividad = "Funcional",
            ClaseCronograma = id,
            Precio = 200
        });

        return Ok();
    }



    [HttpPost("crearClase")]
    public IActionResult CrearClase([FromBody] ClaseCronograma claseCronograma)
    {
        try {
         var clases= _claseRepo.ClasesCronogramaActivas();
         TimeOnly limiteInferior = claseCronograma.Hora.AddHours(-1);
         TimeOnly limiteSuperior = claseCronograma.Hora.AddHours(1);
         var claseincompatibles = clases.FirstOrDefault(c => c.Dia == claseCronograma.Dia && c.UsuarioId == claseCronograma.UsuarioId && c.Hora >= limiteInferior && c.Hora <= limiteSuperior);
        if (claseincompatibles != null)
        {
            return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
        }
         _claseRepo.AgregarClaseCronograma(claseCronograma);
         DayOfWeek? diaObjetivo = ObtenerDayOfWeek(claseCronograma.Dia);
            if (diaObjetivo == null)
            {
                return BadRequest(new { mensaje = "Día de la semana no válido" });
            }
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
                ClaseReal nuevaClase = new ClaseReal(claseCronograma.NombreActividad,claseCronograma.Descripcion,claseCronograma.Precio,claseCronograma.Cupo,claseCronograma.UsuarioId,fechaYHoraClase,claseCronograma.Id);
                AgregarClaseReal(nuevaClase);
            }
        }
            Usuario profe= _usuariorepo.getUsuario(claseCronograma.UsuarioId);
           try{ _email.mandarMensajeClaseAsignada(profe.Email, profe.Nombre,profe.Apellido,claseCronograma.Dia,claseCronograma.Hora);}
           catch(Exception ex)
            {
                Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
            }

        return Ok(new { mensaje = "Clase creada exitosamente" });
        }
        catch  (Exception ex)
        {
            return NotFound(new{ mensaje = ex.Message});
        }
    }

    [HttpGet("{id}")]
    public ActionResult<ClaseCronograma> ObtenerClaseCronograma(int id)
    {
        try {
        var clase = _claseRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { mensaje = "No se encontró la clase." });
        }
        return Ok(clase);
        }
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
    }

    [HttpDelete("eliminar/{id}")]
    public IActionResult EliminarClase(int id)
    {
        try {
        ClaseCronograma clase = _claseRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { mensaje = "No se encontró la clase a eliminar." });
        }
        _claseRepo.EliminarClaseCronograma(id);
        return Ok(new { mensaje = "Clase eliminada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
    }

    [HttpPut("editar")]
    public IActionResult EditarClaseCronograma([FromBody] ClaseCronograma claseCronograma)
    {
        try {
         var clases= _claseRepo.ClasesCronogramaActivas();
        var claseincompatibles = clases.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1 )||(claseincompatibles != null && claseincompatibles.Count() > 0 && claseincompatibles.First().Id != claseCronograma.Id))
        {
            return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
        }
        _claseRepo.EditarClaseCronograma(claseCronograma);
        return Ok(new { mensaje = "Clase editada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
    }

    [HttpPut("cancelar/{id}")]
    public IActionResult CancelarClase(int id)
    {
        try {
           var clase= _claseRepo.ObtenerClaseRealPorId(id);
           if (clase == null)           {
               return NotFound(new { mensaje = "No se encontró la clase a cancelar." });
           }
         _claseRepo.CancelarClaseReal(clase);
        return Ok(new { mensaje = "Clase cancelada exitosamente" });}
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
    }
    public IActionResult EditarClaseReal([FromBody] ClaseReal claseReal)
    {
        try {
        var clases= _claseRepo.ClasesRealesActivas();
        var claseincompatibles = clases.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1)||(claseincompatibles != null && claseincompatibles.First().Id != claseReal.Id))
        {
            return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
        }
        _claseRepo.EditarClaseReal(claseReal);
        return Ok(new { mensaje = "Clase editada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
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

    private bool AgregarClaseReal( ClaseReal claseReal)
    {
        try {
        List<ClaseReal> ClasesActivas= _claseRepo.ClasesRealesActivas();
        var claseincompatibles = ClasesActivas.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
        if (claseincompatibles == null || claseincompatibles.Count() == 0)
        {
            _claseRepo.AgregarClaseReal(claseReal);
            return true;
        }
        return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}