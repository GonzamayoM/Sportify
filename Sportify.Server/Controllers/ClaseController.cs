using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Enums;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaseController : ControllerBase
{

    private readonly ClaseRepo _claseR;

    public ClaseController(ClaseRepo claseR)
    {
        this._claseR = claseR;
    }

    [Route("cronograma")]
    [HttpGet]
    public IActionResult GetCronogramaSemana()
    {
        
        // Traigo todos las clases del cronograma y los agrupo dos veces
        // Primero los agrupo por el nombre de la actividad, donde cada actividad va a tener una lista
        // Pero esa segunda lista lo vuelvo a agrupar por dia, en donde cada dia va a tener listas segun los horarios con finalmente las clases
        
        // Cambiar a futuro a unicamente id de clases reales de la semana
        
        return Ok(_claseR.GetClaseCronogramas()
            .Result
            .GroupBy(c=> c.NombreActividad)
            .ToDictionary(
                act => act.Key,
                act => Enumerable.Range(1,7)
                    .Select(dia=>
                        act
                        .Where(c=> (int)c.Dia+1 == dia)
                        .GroupBy(cla => cla.Hora.ToString("HH:mm"))
                        .ToDictionary(
                            cla => cla.Key,
                            cla => cla
                            )
                    )
                ) 
        );
    }

    // Utilizado para testear
    
    [HttpPost]
    public IActionResult CrearClase()
    {
        
        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.jueves,
            Hora = new TimeOnly(5, 55),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            Precio = 200
        });
        
        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.jueves,
            Hora = new TimeOnly(5, 55),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            Precio = 200
        });
        
        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.domingo,
            Hora = new TimeOnly(18, 00),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            Precio = 200
        });
        
        /*_claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.miercoles,
            Hora = new TimeOnly(14, 20),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            Precio = 200
        });

        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.lunes,
            Hora = new TimeOnly(18, 00),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Yoga",
            Precio = 200
        });


        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.domingo,
            Hora = new TimeOnly(00, 00),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Pilates",
            Precio = 200
        });
        
        _claseR.crearclasepqelwachindeemiliotardaunabanda(new ClaseCronograma
        {
            Cupo = 20,
            Dia = Dia.martes,
            Hora = new TimeOnly(8, 17),
            Eliminado = false,
            UsuarioId = 1,
            NombreActividad = "Funcional",
            Precio = 200
        });*/

        return Ok();
    }

}