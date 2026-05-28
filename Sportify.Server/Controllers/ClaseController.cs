using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using Sportify.Server.Services;
using System.Runtime.CompilerServices;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{
    
    private readonly ClaseRepo _claseRepo;
    private readonly ClassRepo _classRepo;
    private readonly UsuarioRepo _usuariorepo;
    private readonly ClaseHistorialRepo _clasehistorialrepo; 
    private readonly EmailService _email;

    // Inyecta los servicios en el constructor (segun gonza)
    public ClaseController( ClaseRepo claseRepo, UsuarioRepo usuariorepo,EmailService email, ClaseHistorialRepo historialRepo, ClassRepo classRepo)
    {
        _claseRepo = claseRepo;
        _usuariorepo= usuariorepo;
        _email= email;
        _clasehistorialrepo=historialRepo;
        _classRepo=classRepo;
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
    
    /*
    [HttpPost]
    public async Task<IActionResult> CrearClase()
    {
        /*ClaseCronograma id = _claseRepo.AddUsuario();#1#
        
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
    }*/



    [HttpPost("crearClase")]
    public IActionResult CrearClase([FromBody] ClaseCronograma claseCronograma)
    {
        try {
         var clases= _classRepo.ClasesCronogramaActivas();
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
        var clase = _classRepo.ObtenerClaseCronogramaPorId(id);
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
     [HttpGet("getreal")]
    public ActionResult<ClaseCronograma> ObtenerClaseReal([FromBody]int id)
    {
        try {
        var clase = _classRepo.ObtenerClaseRealPorId(id);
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

    [HttpPut("eliminar")]
    public IActionResult EliminarClase([FromBody]int id)
    {
        try {
        ClaseCronograma clase = _classRepo.ObtenerClaseCronogramaPorId(id);
        if (clase == null)
        {
            return NotFound(new { mensaje = "No se encontró la clase a eliminar." });
        }
        _classRepo.EliminarClaseCronograma(id);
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
         var clases= _classRepo.ClasesCronogramaActivas();
        var claseincompatibles = clases.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId).ToList();
        if ((claseincompatibles != null && claseincompatibles.Count() > 1 )||(claseincompatibles != null && claseincompatibles.Count() > 0 && claseincompatibles.First().Id != claseCronograma.Id))
        {
            return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
        }
        ClaseCronograma claseantigua= _classRepo.ObtenerClaseCronogramaPorId(claseCronograma.Id);
        if (claseantigua.UsuarioId != claseCronograma.UsuarioId)
            {
                Usuario profe= _usuariorepo.getUsuario(claseCronograma.UsuarioId);
                try{
                _email.mandarMensajeClaseAsignada(profe.Email, profe.Nombre,profe.Apellido,claseCronograma.Dia,claseCronograma.Hora);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                }
            }
        _classRepo.EditarClaseCronograma(claseCronograma);
        List<ClaseReal> clasesreales=  _classRepo.getClasesReales(claseCronograma.Id);
         foreach (ClaseReal clase in clasesreales)
            {
                var usuarios= _clasehistorialrepo.getInscriptos(clase.Id);
                foreach (int id in usuarios)
                {
                    Usuario usuario= _usuariorepo.getUsuario(id);
                    if (usuario != null)
                    {
                        try{_email.mandarMensajeClaseModificada(usuario.Email,usuario.Nombre,usuario.Apellido,clase.NombreActividad);}
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                        }
                    }
                }
            }
        this.EditarClaseReal(claseCronograma);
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
           var clase= _classRepo.ObtenerClaseRealPorId(id);
           if (clase == null)           {
               return NotFound(new { mensaje = "No se encontró la clase a cancelar." });
           }
         _classRepo.CancelarClaseReal(clase);
        return Ok(new { mensaje = "Clase cancelada exitosamente" });}
        catch (Exception ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
    }
    public IActionResult EditarClaseReal(ClaseCronograma cronograma)
    {
        try {
        DayOfWeek? diaObjetivo = ObtenerDayOfWeek(cronograma.Dia);
            if (diaObjetivo == null)
            {
                return BadRequest(new { mensaje = "Día de la semana no válido" });
            }
        DateTime hoy = DateTime.Today;
        int añoActual = hoy.Year;
        int mesActual = hoy.Month;
        int ultimoDiaMes = DateTime.DaysInMonth(añoActual, mesActual);
        int posicion=0;
        List<ClaseReal> clases= _classRepo.getClasesOrdenadas(cronograma.Id);
        for (int dia = hoy.Day; dia <= ultimoDiaMes; dia++)
        {
            DateTime fechaEvaluar = new DateTime(añoActual, mesActual, dia);
            if (fechaEvaluar.DayOfWeek == diaObjetivo.Value)
            {
                DateTime fechaYHoraClase = new DateTime(añoActual, mesActual, dia, cronograma.Hora.Hour, cronograma.Hora.Minute, 0);
                ClaseReal nuevaClase = new ClaseReal(cronograma.NombreActividad,cronograma.Descripcion,cronograma.Precio,cronograma.Cupo,cronograma.UsuarioId,fechaYHoraClase,cronograma.Id);
                if (clases.Count() > posicion && clases[posicion].Cancelado != true){
                nuevaClase.Id = clases[posicion].Id;
                _classRepo.EditarClaseReal(nuevaClase);
                }
                posicion++;
            }
        }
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
            _classRepo.AgregarClaseReal(claseReal);
            return true;
        }
        return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    [HttpGet("clasesCronograma")]
    public ActionResult<ClaseCronograma> GetClasesCronograma()
    {
        try{
           var clases =_classRepo.ClasesCronogramaActivas();
        return Ok(clases);}
        catch(Exception ex)
        {
            return BadRequest(new {message="error al conseguir las clases"});
        }
    }
}