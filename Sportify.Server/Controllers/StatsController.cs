using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
using Sportify.Server.ViewModel.Stats;
using Sportify.Server.Enums;
using Sportify.Server.Context;
using Microsoft.EntityFrameworkCore;

namespace Sportify.server.controllers
{
    [ApiController]

    [Route("api/[controller]")]
    
    public class StatsController : ControllerBase
    {
    
        private readonly SportifyDB _context;

        public StatsController(UserManager<Usuario> userManager, SportifyDB context)
        {
            _context = context;
        }

        [HttpGet("stats-ganancias")]
        public async Task<IActionResult> GetGanancias(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                Console.WriteLine($"fechaDesde: {fechaDesde}, fechaHasta: {fechaHasta}");

                var anotados = await _context.Anotados
                    .Include(a => a.Clase)
                    .Where(a =>
                        a.Clase != null &&
                        a.Clase.Fecha >= fechaDesde &&
                        a.Clase.Fecha <= fechaHasta &&
                        !a.Clase.Cancelado &&
                        (
                            a.EstadoInscripcion == EstadoInscripcion.seniado ||
                            a.EstadoInscripcion == EstadoInscripcion.completo
                        ))
                    .ToListAsync();

                    Console.WriteLine($"anotados count: {anotados.Count}");

                var ganancias = anotados
                    .GroupBy(a => a.Clase!.Fecha.Date)
                    .Select(g => new StatsGananciasVM
                    {
                        Fecha = g.Key,
                        Ganancia = g.Sum(a =>
                        {
                            double importe = (a.EstadoInscripcion == EstadoInscripcion.seniado)
                                ? a.Clase!.Precio / 2
                                : a.Clase!.Precio;

                            if (a.Recargo)
                                importe *= 1.25;

                            return importe;
                        })
                    })
                    .OrderBy(g => g.Fecha)
                    .ToList();
                
                return Ok(ganancias);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = e.Message });
            }
            
        }

        [HttpGet("stats-membresias")]
        public async Task<IActionResult> GetStatMembresia(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                var cantMembresias = await _context.Membresias
                    .Where(m =>
                        m.FechaInicio >= fechaDesde &&
                        m.FechaInicio <= fechaHasta
                    )
                    .ToListAsync();

                var membresias = cantMembresias
                    .GroupBy(m => m.FechaInicio.Date)
                    .Select(m => new StatsMembresiaVM
                    {
                        Fecha = m.Key,
                        Cantidad = m.Count()
                    })
                    .OrderBy(m => m.Fecha)
                    .ToList();

                return Ok(membresias);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }

        [HttpGet("stats-asistencia")]
        public async Task<IActionResult> GetStatAsistencia(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                var clases = await _context.ClaseReales
                    .Where(c =>
                        !c.Cancelado &&
                        !c.ClaseCronograma!.Eliminado &&
                        c.Fecha >= fechaDesde &&
                        c.Fecha <= fechaHasta)
                    .ToListAsync();

                var ids = clases.Select(c => c.Id).ToList();

                var anotados = await _context.Anotados
                    .Where(a => ids.Contains(a.ClaseRealId))
                    .ToListAsync();
                
                var historial = await _context.ClaseHistorial
                    .Where(h =>
                        ids.Contains(h.ClaseRealId) &&
                        h.Asistio)
                    .ToListAsync();

                List<StatsAsistenciaVM> resultado = new();

                foreach (var actividad in Enum.GetValues<Actividad>())
                {
                    var anotadosActividad = anotados
                        .Where(a => a.Clase!.NombreActividad == actividad.ToString())
                        .ToList();
                    
                    int cantidadClases = anotadosActividad
                        .Select(a => a.ClaseRealId)
                        .Distinct()
                        .Count();
                    
                    int reservas = anotadosActividad.Count(a =>
                        a.EstadoInscripcion == EstadoInscripcion.seniado ||
                        a.EstadoInscripcion == EstadoInscripcion.completo ||
                        a.EstadoInscripcion == EstadoInscripcion.cupon);
                    
                    int cancelaciones = anotadosActividad.Count(a => a.Cancelado);

                    int asistencias = historial.Count(h =>
                        anotadosActividad.Any(a =>
                            a.ClaseRealId == h.ClaseRealId &&
                            a.UsuarioId == h.UsuarioId));
                    
                    double porcentajeAsistencia = (reservas == 0)
                        ? 0
                        : asistencias * 100.0 / reservas;

                    double porcentajeCancelacion = (reservas == 0)
                        ? 0
                        : cancelaciones * 100.0 / reservas;

                    resultado.Add(new StatsAsistenciaVM
                    {
                        Actividad = actividad.ToString(),
                        CantidadClases = cantidadClases,
                        Reservas = reservas,
                        Asistencias = asistencias,
                        Cancelaciones = cancelaciones,
                        PorcentajeAsistencia = porcentajeAsistencia,
                        PorcentajeCancelacion = porcentajeCancelacion
                    });
                
                }

                return Ok(resultado);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }

        [HttpGet("stats-actividades")]
        public async Task<IActionResult> GetStatsActividades(DateTime fechaDesde, DateTime fechaHasta, string actividad)
        {
            try
            {
                var hoy = DateTime.Now;

                var usuarios = await _context.Anotados
                    .Where(a =>
                        !a.Cancelado &&
                        !a.Clase!.Cancelado &&
                        !a.Clase.ClaseCronograma!.Eliminado &&
                        a.Clase.Fecha >= fechaDesde &&
                        a.Clase.Fecha <= fechaHasta &&
                        a.Clase.NombreActividad == actividad &&
                        (
                            a.EstadoInscripcion == EstadoInscripcion.completo ||
                            a.EstadoInscripcion == EstadoInscripcion.seniado ||
                            a.EstadoInscripcion == EstadoInscripcion.cupon
                        ) &&
                        (
                            a.Clase.Fecha >= hoy ||

                            _context.ClaseHistorial.Any(h =>
                                h.ClaseRealId == a.ClaseRealId &&
                                h.UsuarioId == a.UsuarioId &&
                                h.Asistio)
                        )
                    )
                    .Select(a => new
                    {
                        a.UsuarioId,
                        a.Usuario!.Genero,
                        a.Usuario.Nacimiento
                    })
                    .Distinct()
                    .ToListAsync();

                var resultado = new[]
                {
                    new StatsActividadesVM { RangoEdad = "12-30" },
                    new StatsActividadesVM { RangoEdad = "30-40" },
                    new StatsActividadesVM { RangoEdad = "40-50" },
                    new StatsActividadesVM { RangoEdad = "50-60" },
                    new StatsActividadesVM { RangoEdad = "60-70" },
                    new StatsActividadesVM { RangoEdad = "70+" }
                };

                foreach (var usuario in usuarios)
                {
                    int edad = hoy.Year - usuario.Nacimiento.Year;

                    if (usuario.Nacimiento.Date > hoy.AddYears(-edad))
                        edad--;

                    StatsActividadesVM grupo;

                    if (edad < 30)
                        grupo = resultado[0];
                    else if (edad < 40)
                        grupo = resultado[1];
                    else if (edad < 50)
                        grupo = resultado[2];
                    else if (edad < 60)
                        grupo = resultado[3];
                    else if (edad < 70)
                        grupo = resultado[4];
                    else
                        grupo = resultado[5];

                    switch (usuario.Genero)
                    {
                        case Genero.masculino:
                            grupo.Hombres++;
                            break;

                        case Genero.femenino :
                            grupo.Mujeres++;
                            break;

                        default:
                            grupo.Otros++;
                            break;
                    }
                }

                return Ok(resultado);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = e.Message });
            }
            
        }


    }
}