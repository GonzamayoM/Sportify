using System;
using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarRestoController : ControllerBase
{
    private readonly PagarRestoRepo _pagarRestoRepo;

    public PagarRestoController(PagarRestoRepo pagarRestoRepo)
    {
        _pagarRestoRepo = pagarRestoRepo;
    }

    // TODO: se le deberia indicar al user la cantidad de clases a pagar que tiene al entrar en esta pestaña
    [HttpGet("CantidadClases")]
    public IActionResult getCantClasesAPagar(int id)
    {
        try{
            int clasesAPagar = _pagarRestoRepo.GetClasesAPagar(id).Count; 

            if (clasesAPagar <= 0)
            {
                return NotFound();
            }
            return Ok(clasesAPagar);
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    // retorna una lista de clasesReal pertenecientes al user actual y sin pagar
    // TODO: en frontend, esto deberia ser una check list o algo asi, donde el user seleccione las clases que quiere 
    // pagar y luego, al presionar un boton, lo rediriga al sistema de pago 
    [HttpGet("ClasesPagar")]
    public IActionResult getClasesAPagar(int id)
    {
        try {
            List<ClaseReal?> clasesAPagar = _pagarRestoRepo.GetClasesAPagar(id); 

            if (clasesAPagar.Count <= 0)
            {
                return NotFound();
            }

            return Ok(clasesAPagar);
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

   

    // TODO: la idea es hacere un popup que muestre el precio total a pagar en base a las 
    // clase que se seleccionaron y de la opcion de pagar con mp o con tarjeta o de 
    // cagonear. En ese momento se pasa el precio como parametro y cualquier otro parametro
    // necesario. Pero esto lo voy a hacer todo en frontend 
    // tenes que mandar dos funciones, una que se ejecutara si se realiza el pago y otra que se ejecutara si no se realiza
    // en la que se ejecuta si se realiza el pago tenes que poner que se vaya a la base de datos y se marquen todas las 
    // clases pagadas como pagadas 
}
