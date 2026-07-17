using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using Sportify.Server.Services;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Dataflow;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Quartz;
using Sportify.Server.Controllers.DTOs;

namespace Sportify.Server.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{

    private readonly AnotadosRepo _anotadosRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly UsuarioRepo _usuariorepo;
    private readonly EmailService _email;
    private readonly UserManager<Usuario> _userManager;
    private readonly ISchedulerFactory _scheduler;

    private readonly UsuariosXClaseRepo _usuariosXClaseRepo;

    // Inyecta los servicios en el constructor (segun gonza)
    public ClaseController(ISchedulerFactory scheduler, ClaseRepo claseRepo, UsuarioRepo usuariorepo, EmailService email, AnotadosRepo anotadosRepo, UserManager<Usuario> userManager, UsuariosXClaseRepo usuariosXClaseRepo)
    {
        _claseRepo = claseRepo;
        _usuariorepo = usuariorepo;
        _email = email;
        _anotadosRepo = anotadosRepo;
        _userManager = userManager;
        _usuariosXClaseRepo = usuariosXClaseRepo;
        _scheduler = scheduler;
    }

    [Route("cronograma")]
    [HttpGet]
    public async Task<IActionResult> GetCronogramaSemana([FromQuery] String? actividad, [FromQuery] bool disponibles)
    {
        try
        {
            return Ok(await _claseRepo.GetClaseCronogramas(actividad, disponibles));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, e.Message);
        }
    }

    [HttpPost("crearClase")]
    public IActionResult CrearClase([FromBody] ClaseCronograma claseCronograma)
    {
        try
        {
            var clases = _claseRepo.ClasesCronogramaActivas();
            TimeOnly limiteInferior = claseCronograma.Hora.AddHours(-1);
            TimeOnly limiteSuperior = claseCronograma.Hora.AddHours(1);
            var claseincompatibles = clases.FirstOrDefault(c => c.Dia == claseCronograma.Dia && c.UsuarioId == claseCronograma.UsuarioId && c.Hora > limiteInferior && c.Hora < limiteSuperior);
            if (claseincompatibles != null)
            {
                return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
            }
            claseincompatibles = clases.FirstOrDefault(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.NombreActividad == claseCronograma.NombreActividad);
            if (claseincompatibles != null)
            {
                return BadRequest(new { mensaje = "Ya existe una clase de esa actividad en ese horario y dia" });
            }
            List<ClaseCronograma> clasescrono = _claseRepo.ClasesCronogramaActivas();
            clasescrono = clasescrono.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora).ToList();
            if (clasescrono.Count() >= 0)
            {
                int cupos = 0;
                clasescrono.ForEach(c => cupos += c.Cupo);
                if ((cupos + claseCronograma.Cupo) > 30)
                {
                    return BadRequest(new { mensaje = "el cupo ingresado supera el limite del gimnasio, cupo permitido : " + (30 - (cupos)) });
                }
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
            int diasmes = hoy.Day;
            for (int i = 0; i < 2; i++)
            {
                int ultimoDiaMes = DateTime.DaysInMonth(añoActual, mesActual);
                for (int dia = diasmes; dia <= ultimoDiaMes; dia++)
                {
                    DateTime fechaEvaluar = new DateTime(añoActual, mesActual, dia);
                    if (fechaEvaluar.DayOfWeek == diaObjetivo.Value)
                    {
                        DateTime fechaYHoraClase = new DateTime(añoActual, mesActual, dia, claseCronograma.Hora.Hour, claseCronograma.Hora.Minute, 0);
                        ClaseReal nuevaClase = new ClaseReal(claseCronograma.NombreActividad, claseCronograma.Descripcion, claseCronograma.Precio, claseCronograma.Cupo, claseCronograma.UsuarioId, fechaYHoraClase, claseCronograma.Id);
                        AgregarClaseReal(nuevaClase);
                    }
                }
                mesActual++;
                diasmes = 1;
                if (mesActual == 13)
                {
                    mesActual = 1;
                    añoActual++;
                }
            }
            Usuario profe = _usuariorepo.getUsuario(claseCronograma.UsuarioId);
            try { _email.mandarMensajeClaseAsignada(profe.Email, profe.Nombre, profe.Apellido, claseCronograma.Dia, claseCronograma.Hora); }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
            }

            return Ok(new { mensaje = "Clase creada exitosamente" });
        }
        catch (Exception ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("getClaseCronogramaId")]
    public async Task<IActionResult> getClaseCronogramaId([FromQuery] int idClaseReal)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await _claseRepo.getIdClaseCronograma(idClaseReal));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<ClaseReal> ObtenerClaseCronograma(int id)
    {
        try
        {
            var clase = _claseRepo.ObtenerClaseCronogramaPorId(id);
            if (clase == null)
            {
                return NotFound(new { mensaje = "No se encontró la clase." });
            }
            return Ok(clase);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("getreal")]
    public ActionResult<ClaseReal> ObtenerClaseReal([FromQuery] int id = -1)
    {
        try
        {
            var clase = _claseRepo.ObtenerClaseRealPorId(id);
            if (clase == null)
            {
                return NotFound(new { mensaje = "No se encontró la clase." });
            }
            return Ok(clase);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("eliminar")]
    public IActionResult EliminarClase([FromBody] int id)
    {
        try
        {
            ClaseCronograma clase = _claseRepo.ObtenerClaseCronogramaPorId(id);
            if (clase == null)
            {
                return NotFound(new { mensaje = "No se encontró la clase a eliminar." });
            }
            List<ClaseReal> clasesreales = _claseRepo.getClasesReales(clase.Id);
            foreach (ClaseReal clasere in clasesreales)
            {
                List<int> usuarios = _anotadosRepo.getInscriptos(clasere.Id);
                foreach (int idu in usuarios)
                {
                    Usuario usuario = _usuariorepo.getUsuario(idu);
                    if (usuario != null)
                    {
                        try
                        {
                            if (verificarMembresia(usuario.Id, clasere.ClaseCronogramaId))
                            {
                                _email.mandarMensajeClaseEliminadaReal(usuario.Email, usuario.Nombre, usuario.Apellido, clasere.NombreActividad, clasere.Fecha);
                            }
                            else
                            {
                                _email.mandarMensajeClaseEliminadaReal2(usuario.Email, usuario.Nombre, usuario.Apellido, clasere.NombreActividad, clasere.Fecha);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                        }
                    }
                }
                usuarios = _anotadosRepo.getSeniados(clasere.Id);
                Console.WriteLine($"llegueeeee");
                foreach (int idu in usuarios)

                {
                    Console.WriteLine(idu);
                    if (verificarMembresia(idu, clasere.ClaseCronogramaId))
                    {
                        _usuariorepo.agregarCupones(idu);
                    }
                    Console.WriteLine("VAAAAAAAAAAAAAAAAAAAAAAADLOSLD");
                    _anotadosRepo.cancelarTurno(idu, clasere.Id);

                }
                Console.WriteLine("wachoooooo");
                
                _scheduler.GetScheduler().Result
                    .UnscheduleJob(new TriggerKey("ClaseHistorial" + clasere.Id, "ClaseHistorialService"));
            }
            
            _claseRepo.EliminarClaseCronograma(id);
            return Ok(new { mensaje = "Clase eliminada exitosamente" });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("editar")]
    public async Task<IActionResult> EditarClaseCronograma([FromBody] ClaseCronograma claseCronograma)
    {
        try
        {
            var clases = _claseRepo.ClasesCronogramaActivas();
            var claseincompatibles = clases.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora && c.UsuarioId == claseCronograma.UsuarioId).ToList();
            if ((claseincompatibles != null && claseincompatibles.Count() > 1) || (claseincompatibles != null && claseincompatibles.Count() > 0 && claseincompatibles.First().Id != claseCronograma.Id))
            {
                return BadRequest(new { mensaje = "El profesor ya tiene una clase asignada en ese horario" });
            }
            List<ClaseCronograma> clasescrono = _claseRepo.ClasesCronogramaActivas();
            clasescrono = clasescrono.Where(c => c.Dia == claseCronograma.Dia && c.Hora == claseCronograma.Hora).ToList();
            if (clasescrono.Count() > 0)
            {
                int cupos = 0;
                clasescrono.ForEach(c => cupos += c.Cupo);
                ClaseCronograma cla_crono = _claseRepo.ObtenerClaseCronogramaPorId(claseCronograma.Id);
                cupos -= cla_crono.Cupo;
                if ((cupos + claseCronograma.Cupo) > 30)
                {
                    return BadRequest(new { mensaje = "el cupo ingresado supera el limite del gimnasio, cupo permitido : " + (30 - (cupos)) });
                }
            }
            ClaseCronograma claseantigua = _claseRepo.ObtenerClaseCronogramaPorId(claseCronograma.Id);
            if (claseantigua.UsuarioId != claseCronograma.UsuarioId)
            {
                Usuario profe = _usuariorepo.getUsuario(claseCronograma.UsuarioId);
                try
                {
                    _email.mandarMensajeClaseAsignada(profe.Email, profe.Nombre, profe.Apellido, claseCronograma.Dia, claseCronograma.Hora);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                }
            }
            _claseRepo.EditarClaseCronograma(claseCronograma);
            List<ClaseReal> clasesreales = _claseRepo.getClasesReales(claseCronograma.Id);
            foreach (ClaseReal clase in clasesreales)
            {
                Console.WriteLine("modificada1: " + clase.Id);
                var usuarios = _anotadosRepo.getInscriptos(clase.Id);
                foreach (int id in usuarios)
                {
                    Usuario usuario = _usuariorepo.getUsuario(id);
                    if (usuario != null)
                    {
                        try { _email.mandarMensajeClaseModificadaReal(usuario.Email, usuario.Nombre, usuario.Apellido, clase.NombreActividad, clase.Fecha); }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                        }
                    }
                }
            }
            await this.EditarClaseReal(claseCronograma);
            return Ok(new { mensaje = "Clase editada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("cancelar")]
    public IActionResult CancelarClase([FromBody] int id)
    {
        try
        {
            var clase = _claseRepo.ObtenerClaseRealPorId(id);
            if (clase == null)
            {
                return NotFound(new { mensaje = "No se encontró la clase a cancelar." });
            }
            List<int> usuarios = _anotadosRepo.getInscriptos(clase.Id);

            foreach (int idu in usuarios)
            {
                Usuario usuario = _usuariorepo.getUsuario(idu);
                if (usuario != null)
                {
                    try
                    {
                        if (verificarMembresia(usuario.Id, clase.ClaseCronogramaId))
                        {
                            _email.mandarMensajeClaseEliminadaReal(usuario.Email, usuario.Nombre, usuario.Apellido, clase.NombreActividad, clase.Fecha);
                        }
                        else
                        {
                            _email.mandarMensajeClaseEliminadaReal2(usuario.Email, usuario.Nombre, usuario.Apellido, clase.NombreActividad, clase.Fecha);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                    }
                }
            }
            usuarios = _anotadosRepo.getSeniados(clase.Id);
            foreach (int idu in usuarios)
            {
                if (verificarMembresia(idu, clase.ClaseCronogramaId))
                {
                    _usuariorepo.agregarCupones(idu);
                }
                _anotadosRepo.cancelarTurno(idu, clase.Id);

            }
            _claseRepo.CancelarClaseReal(clase);
            
            _scheduler.GetScheduler().Result
                .UnscheduleJob(new TriggerKey("ClaseHistorial" + id, "ClaseHistorialService"));
            
            return Ok(new { mensaje = "Clase cancelada exitosamente" });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    public async Task<IActionResult> EditarClaseReal(ClaseCronograma cronograma)
    {
        try
        {
            /*DayOfWeek? diaObjetivo = ObtenerDayOfWeek(cronograma.Dia);
                if (diaObjetivo == null)
                {
                    return BadRequest(new { mensaje = "Día de la semana no válido" });
                }
            DateTime hoy = DateTime.Now;
            int añoActual = hoy.Year;
            int mesActual = hoy.Month;
            int ultimoDiaMes = DateTime.DaysInMonth(añoActual, mesActual);
            int posicion=0;
            List<ClaseReal> clases= _claseRepo.getClasesOrdenadas(cronograma.Id);
            for (int dia = hoy.Day; dia <= ultimoDiaMes; dia++)
            {
                DateTime fechaEvaluar = new DateTime(añoActual, mesActual, dia);
                if (fechaEvaluar.DayOfWeek == diaObjetivo.Value)
                {
                    DateTime fechaYHoraClase = new DateTime(añoActual, mesActual, dia, cronograma.Hora.Hour, cronograma.Hora.Minute, 0);
                    ClaseReal nuevaClase = new ClaseReal(cronograma.NombreActividad,cronograma.Descripcion,cronograma.Precio,cronograma.Cupo,cronograma.UsuarioId,fechaYHoraClase,cronograma.Id);
                    nuevaClase.Inscriptos = clases[posicion].Inscriptos;
                    if (clases.Count > posicion && clases[posicion].Cancelado != true){
                        nuevaClase.Id = clases[posicion].Id;

                            if (clases[posicion].Cupo < nuevaClase.Cupo)
                            {

                                List<Anotado> cantidadInscriptos = _turnoRepo.TieneListadeespera(nuevaClase.Id);

                                if (cantidadInscriptos.Count > 0)
                                {
                                    int posusuarioEspera = 0;
                                    for (int i = 0; (i < cantidadInscriptos.Count) && (i < (nuevaClase.Cupo - clases[posicion].Cupo)); i++)
                                    {
                                        await _avanzarListaEsperaService.Execute(nuevaClase.Id, cantidadInscriptos[posusuarioEspera].UsuarioId);
                                        _anotadosRepo.cancelarTurno(cantidadInscriptos[posusuarioEspera].UsuarioId, nuevaClase.Id);
                                        nuevaClase.Inscriptos++;
                                        posusuarioEspera++;
                                    }
                                }
                        }
                        _claseRepo.EditarClaseReal(nuevaClase);
                    }
                    posicion++;
                }
            }*/
            List<ClaseReal> clasesaEditar = _claseRepo.getClasesOrdenadas(cronograma.Id);
            foreach (ClaseReal clasereal in clasesaEditar)
            {
                clasereal.Cupo = cronograma.Cupo;
                clasereal.Descripcion = cronograma.Descripcion;
                clasereal.UsuarioId = cronograma.UsuarioId;
                clasereal.Precio = cronograma.Precio;
                _claseRepo.EditarClaseReal(clasereal);
            }
            return Ok(new { mensaje = "Clase editada exitosamente" });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    private DayOfWeek? ObtenerDayOfWeek(Dia dia)
    {

        if (dia == Dia.domingo) { return DayOfWeek.Sunday; }
        if (dia == Dia.lunes) { return DayOfWeek.Monday; }
        if (dia == Dia.martes) return DayOfWeek.Tuesday;
        if (dia == Dia.miercoles) return DayOfWeek.Wednesday;
        if (dia == Dia.jueves) return DayOfWeek.Thursday;
        if (dia == Dia.viernes) return DayOfWeek.Friday;
        if (dia == Dia.sabado) return DayOfWeek.Saturday;
        return null;

    }

    private bool AgregarClaseReal(ClaseReal claseReal)
    {
        try
        {
            List<ClaseReal> ClasesActivas = _claseRepo.ClasesRealesActivas();
            var claseincompatibles = ClasesActivas.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
            if (claseincompatibles == null || claseincompatibles.Count() == 0)
            {
                int idClaseReal = _claseRepo.AgregarClaseReal(claseReal);
                
                
                var builder = JobBuilder.Create<AvanzarListaJob>()
                    .WithIdentity("ClaseHistorial" + idClaseReal, "ClaseHistorialService")
                    .UsingJobData("idClaseReal", idClaseReal)
                    .Build();

                var trigger = TriggerBuilder.Create()
                    .WithIdentity("ClaseHistorial" + idClaseReal, "ClaseHistorialService")
                    .StartAt(claseReal.Fecha.AddMinutes(90))
                    .Build();

                _scheduler.GetScheduler().Result.ScheduleJob(builder, trigger);
                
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
        try
        {
            List<ClaseCronograma> clases = _claseRepo.ClasesCronogramaActivas();
            var clasesOrdenadas = clases.OrderBy(c => c.Dia).ThenBy(c => c.Hora).ToList();
            return Ok(clasesOrdenadas);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "error al conseguir las clases" });
        }
    }
    [HttpGet("reales")]
    public ActionResult<ClaseReal> getReales()
    {
        try
        {
            List<ClaseReal> clases = _claseRepo.ClasesRealesActivas();
            clases = clases.OrderBy(c => c.Fecha).ToList();
            return Ok(clases);
        }
        catch (Exception e)
        {
            return BadRequest(new { message = "error al conseguir las clases" });
        }
    }
    [HttpGet("realesProfesor")]
    public ActionResult<ClaseReal> getReales(int id)
    {
        try
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.Parse(userIdString);
            List<ClaseReal> clases = _claseRepo.ClasesRealesActivasProfesor();
            clases = clases.OrderBy(c => c.Fecha).ToList();
            clases = clases.Where(c => c.UsuarioId == userId).ToList();
            return Ok(clases);
        }
        catch (Exception e)
        {
            return BadRequest(new { message = "error al conseguir las clases" });
        }
    }
    [HttpGet("clasesEliminadas")]
    public ActionResult<ClaseCronograma> GetClasesEliminadas()
    {
        try
        {
            var clases = _claseRepo.ClasesCronogramaEliminadas();
            var clasesOrdenadas = clases.OrderBy(c => c.Dia).ThenBy(c => c.Hora).ToList();
            return Ok(clasesOrdenadas);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "error al conseguir las clases" });
        }
    } 
    [HttpGet("clasesRealesMesAct")]
    public async Task<ActionResult<List<int>>> getClasesRealesMesAct([FromQuery] int idClaseCrono, [FromQuery] DateTime fechaClaseInicial, [FromQuery] int semanaInicial)
    {
        try {
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }

            if (semanaInicial == 2)
            {
                fechaClaseInicial = fechaClaseInicial.AddDays(7);
            }

            return Ok(_claseRepo.getClasesRealesMesActual(idClaseCrono, fechaClaseInicial));
        }
        catch (Exception ex)
        {
            return BadRequest(new {message="No se pudieron cargar las clases"});
        }
    } 

    // logica para renovar membresia, tendria que haber hecho un membresiaConttroller lpm
    [HttpGet("clasesRealesRenovar")]
    public async Task<ActionResult<List<int>>> getClasesRealesRenovar([FromQuery] int idClaseCrono)
    {
        try {
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }

            List<int> cr = await _claseRepo.GetClasesRealesReservadas(
                    idClaseCrono, 
                    user.Id, 
                    await _anotadosRepo.getVencimientoMembresia(user.Id, idClaseCrono)
            );
            if (cr.Count <= 0)
            {
                return BadRequest(new {message="No hay clases para renovar, debes esperar al siguiente mes"});
            }

            return Ok(cr);                                                                          
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    } 

    [HttpGet("clasesrealesEliminadas")]
    public ActionResult<ClaseReal> GetClasesRealesEliminadas()
    {
        try
        {
            var clases = _claseRepo.ClasesRealesEliminadas();
            var clasesOrdenadas = clases.OrderBy(c => c.Fecha).ToList();
            Console.WriteLine("aca estot");
            return Ok(clasesOrdenadas);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "error al conseguir las clases" });
        }
    }

    [HttpGet("clasesReales")]
    public ActionResult<List<ClaseReal>> getClasesReales([FromQuery] int id)
    {
        try
        {
            return Ok(_claseRepo.getClasesReales(id));
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "No se pudieron cargar las clases" });
        }
    }
    [HttpGet("getAnotados")]
    public ActionResult<List<int>> getAnotados([FromQuery] int id)
    {
        List<ClaseReal> clases = _claseRepo.getClasesReales(id);
        int max = 0;
        List<int> list = new List<int>();
        foreach (ClaseReal clase in clases)
        {
            List<int> aux = _anotadosRepo.getInscriptos(clase.Id);
            if (aux.Count() > max)
            {
                max = aux.Count();
                list = aux;
            }

        }
        return list;
    }
    [HttpPut("editarReal")]
    public async Task<IActionResult> EditarReal([FromBody] ClaseReal claseReal)
    {
        try
        {
            ClaseReal claseantigua = _claseRepo.ObtenerClaseRealPorId(claseReal.Id);
            List<ClaseReal> clases = _claseRepo.ClasesRealesActivas();
            clases = clases.Where(c => c.Fecha == claseReal.Fecha && c.UsuarioId == claseReal.UsuarioId).ToList();
            if (clases != null)
            {
                foreach (ClaseReal clas in clases)
                {
                    if (clas.Id != claseReal.Id)
                    {
                        throw new Exception("El profesor ya tiene una clase asignada en ese horario");
                    }
                }
            }
            if (claseantigua.UsuarioId != claseReal.UsuarioId)
            {
                Usuario profe = _usuariorepo.getUsuario(claseReal.UsuarioId);
                try
                {
                    _email.mandarMensajeClaseAsignadaReal(profe.Email, profe.Nombre, profe.Apellido, claseReal.Fecha);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                }
                var usuarios = _anotadosRepo.getInscriptos(claseReal.Id);
                foreach (int id in usuarios)
                {
                    Usuario usuario = _usuariorepo.getUsuario(id);
                    if (usuario != null)
                    {
                        try { _email.mandarMensajeClaseModificadaReal(usuario.Email, usuario.Nombre, usuario.Apellido, claseReal.NombreActividad, claseReal.Fecha); }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
                        }
                    }
                }
            }
            _claseRepo.EditarClaseReal(claseReal);
            return Ok();

        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("getClasesRealesConListaDeIds")]
    public async Task<IActionResult> getClasesRealesConListaDeIds([FromQuery] List<int> ids)
    {
        List<ClaseReal> clases = new List<ClaseReal>();
        foreach(int id in ids)
        {
            clases.Add(_claseRepo.ObtenerClaseRealPorId(id));
        }
        return Ok(clases);
    }

    public Boolean verificarMembresia(int id, int cronoid)
    {
        return _anotadosRepo.verificarMembresia(id, cronoid);
    }

    [HttpGet("getclasespasadas")]
    public List<ClaseReal> clasesPasadas()
    {
       List<ClaseReal> clases=  _claseRepo.ClasesPasadas();
       return clases.OrderBy(c => c.Fecha).ToList();
    }
     [HttpGet("getclasespasadasprof")]
    public List<ClaseReal> clasesPasadasprof()
    {
       List<ClaseReal> clases=  _claseRepo.ClasesPasadasprof();
       var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int userId = int.Parse(userIdString);
       clases=clases.Where(c => c.UsuarioId == userId).ToList();
       return clases.OrderBy(c => c.Fecha).ToList();
    }
    [HttpGet("usuariosXClase")]
    public List<UsuariosXClaseDto> getUsuariosXClase([FromQuery] int idclase)
    {
        try
        {
            Console.WriteLine("idclase: " + idclase);
            return _usuariosXClaseRepo.GetUsuariosXClase(idclase);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<UsuariosXClaseDto>();
        }
    }

}