using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{

    private readonly ClaseRepo _claseRepo;

    public ClaseController(ClaseRepo claseR)
    {
        this._claseRepo = claseR;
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

}