using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;
using Sportify.Server.Services;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("turno")]
public class TurnoController : ControllerBase
{

    private readonly TurnoRepo _turnoRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly EmailService _emailService;
    
    public TurnoController(ClaseRepo claseRepo, TurnoRepo turnoRepo, EmailService emailService)
    {
        _claseRepo = claseRepo;
        _turnoRepo = turnoRepo;
        _emailService = emailService;
    }
    
    
    /*[Authorize(Roles = "usuario")]*/
    // Reemplazar idUsuario con _userManager
    [HttpPost("reservar/{idClaseReal}")]
    public async Task<IActionResult> ReservarTurno([FromBody] int idUsuario, [FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            // Verifico que no haya reservado antes
            if (await _turnoRepo.IsUsuarioAnotado(idClaseReal, idUsuario))
                return BadRequest("El usuario ya ha reservado el turno o ya se encuentra en la lista de espera");

            // Si no se incremento el cupo (significa que hay ya maximo inscriptos) entonces debe de anotarse a la lista de espera, no reservar turno
            if (!await _turnoRepo.ReservarTurno(idClaseReal, idUsuario))
                return BadRequest("La clase ya se encuentra llena");
            
            return Created();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    /*[Authorize(Roles = "usuario")]*/
    // Reemplazar idUsuario con _userManager
    [HttpPost("lista-espera/{idClaseReal}")]
    public async Task<IActionResult> AgregarListaEspera([FromBody] int idUsuario, [FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            // Verifico que este la maxima cantidad de inscriptos
            if (!await _claseRepo.IsLleno(idClaseReal))
                return BadRequest("Clase con cupo disponible");
            
            // Verifico que no haya reservado antes
            if (await _turnoRepo.IsUsuarioAnotado(idClaseReal, idUsuario))
                return BadRequest("El usuario ya ha reservado el turno o ya se encuentra en la lista de espera");
            
            // Lo añado a la lista de espera
            await _turnoRepo.EnlistarUsuario(idClaseReal, idUsuario);
            
            // Mandamos el email
            _emailService.MandarMensajeEnlistarse("gonzamayo06@gmail.com", "M", "V", await _turnoRepo.GetPosicionAbsolutaEspera(idClaseReal, idUsuario), await _claseRepo.GetClase(idClaseReal));
            
            return Created();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    /*[Authorize(Roles = "usuario")]*/
    // Reemplazar idUsuario con _userManager
    [HttpPut("confirmar/{idClaseReal}")]
    public async Task<IActionResult> ConfirmarTurno([FromBody] int idUsuario, [FromRoute] int idClaseReal)
    {
        try
        {
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            // Verifico que este en la lista de espera
            if (! await _turnoRepo.IsUsuarioInLista(idClaseReal, idUsuario))
                return BadRequest("El usuario no se encuentra en la lista de espera");

            // Verifico que sea el siguiente en la lista de espera
            if (! await _turnoRepo.IsNextUsuario(idClaseReal, idUsuario))
                return BadRequest("No es el turno del usuario en la lista de espera");
            
            // Si hay cupo confirmo el turno. Si no hay cupo retorno error
            if (! await  _turnoRepo.ConfirmarUsuario(idClaseReal, idUsuario))
                return BadRequest("No hay cupo suficiente en la clase") ;

            return Ok();

        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    /*[Authorize(Roles = "usuario")]*/
    // Reemplazar idUsuario con _userManager
    [HttpGet("proximos/{idUsuario}")]
    public async Task<IActionResult> GetProximos([FromRoute] int idUsuario)
    {
        try
        {
            return Ok(await _turnoRepo.GetProximosTurnos(idUsuario));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, e.Message);
        }
    }
    
    
    // Cancelar turno consideraciones extras:
    // Verficiar fecha para decidir si consigue benificio/recargo
    // En una sola transaccion se tiene que: "eliminar" la reserva ya seniada del usuario
    // y buscar el siguiente usuario en la lista de espera. Si no hay ninguno entonces se baja la cantidad de inscriptos
    // transformandose en una reserva normal, y no en un enlistar. Si existe un usuario entonces se le pone como confirmado
    // Y se le manda email. La lista de asistencias de las clases solo tendran aquellos usuarios que estaban confirmados y seniados
    [HttpDelete]
    public async Task<IActionResult> CancelarTurno([FromBody] int idUsuario)
    {
        try
        {
            return Ok();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}