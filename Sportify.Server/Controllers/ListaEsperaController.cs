using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("reservar-turno")]
public class ListaEsperaController : ControllerBase
{

    private readonly ClaseRepo _claseRepo;

    public ListaEsperaController(ClaseRepo claseRepo)
    {
        _claseRepo = claseRepo;
    }
    
    // Temporal, esperando sistema de pagos .....
    [HttpPost("{idClaseReal}")]
    public async Task<IActionResult> ReservarTurno([FromBody] int idUsuario, int idClaseReal)
    {
        // Verifico que la id existe
        var clase = _claseRepo.GetClaseReal(idClaseReal).Result;
        
        // Si no existe retorno error
        if (clase  == null)
            return NotFound("No se encontro la clase");
        
        // Incremento el cupo si hay lugar
        
        
            
        return Ok();
    }
}