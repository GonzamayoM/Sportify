using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Sportify.Server.Services;

namespace Sportify.Server.Controllers;

[Authorize]
[ApiController]
[Route("PagarCompleto")]
public class PagarCompletoController : ControllerBase
{
    private readonly ClaseRepo _claseRepo;
    private readonly AcreditadosRepo _acreditadosRepo;
    private readonly UserManager<Usuario> _userManager;
    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly TurnoRepo _turnoRepo;
    private readonly EmailService _emailService;

    public PagarCompletoController(ClaseRepo claseRepo, AcreditadosRepo acreditadosRepo, UserManager<Usuario> userManager, PagarSeniaRepo pagarSeniaRepo, TurnoRepo turnoRepo, EmailService emailService)
    {
        _claseRepo = claseRepo;
        _acreditadosRepo = acreditadosRepo;
        _userManager = userManager;
        _pagarSeniaRepo = pagarSeniaRepo;
        _turnoRepo = turnoRepo;
        _emailService = emailService;
    }
    
    [HttpPost("PagarCompletoExito")]
    public async Task<IActionResult> PagarCompletoExito([FromBody] int idClaseReal)
    {
        try {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que no tenga cupon
            if (await _acreditadosRepo.HasUsuarioCupon(user.Id))
                return BadRequest("Tienes un cupon para utilizar!");
            
            // Se deberia de hacer en una transaccion, pero meh:
            
            // Si tiene recargo, se baja las penalizaciones y se pone el boolean de recargo en true
            if (await _pagarSeniaRepo.GetRecargo(user.Id))
            {
                
                // En realidad, si tiene un recargo esto deberiaa ser tambien algo concurrente ya que si
                // compra dos clases al mismo tiempo, se le aplica el recargo a las dos, pero a 
                // estas alturas no importa
                await _pagarSeniaRepo.marcarRecargo(user.Id, idClaseReal);
                await _pagarSeniaRepo.reducirPenalizaciones(user.Id);
            }
            
            // Se cambia estado de comprando a completo
            await _turnoRepo.SetEstadoCompleto(idClaseReal, user.Id);
            
            await _emailService.MandarMensajeTurnoReservadoCompleto(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            
            
            return Ok();
        }
        catch (Exception e) {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPost("PagarCompletoFalla")]
    public async Task<IActionResult> PagarCompletoFalla([FromBody] int idClaseReal)
    {
        try
        {
            Console.WriteLine("EJECUTANDO PAGAR COMPLETO FALLA");
            await _pagarSeniaRepo.onPagoSeniaFail([idClaseReal], (await _userManager.GetUserAsync(User)).Id);
            return Ok();
        }
        catch (Exception e) {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPost("ConfirmarEsperaExito")]
    public async Task<IActionResult> ConfirmarEsperaExito([FromBody] int idClaseReal)
    {
        try {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que este en la primera posicion
            if (!await _turnoRepo.IsNextUsuario(idClaseReal, user.Id))
                return BadRequest("No estas en posicion para confirmar el turno!");
            
            // Verifico que no tenga cupon
            if (await _acreditadosRepo.HasUsuarioCupon(user.Id))
                return BadRequest("Tienes un cupon para utilizar!");
            
            // Se deberia de hacer en una transaccion, pero meh:
            
            // Si tiene recargo, se baja las penalizaciones y se pone el boolean de recargo en true
            if (await _pagarSeniaRepo.GetRecargo(user.Id))
            {
                
                // En realidad, si tiene un recargo esto deberiaa ser tambien algo concurrente ya que si
                // compra dos clases al mismo tiempo, se le aplica el recargo a las dos, pero a 
                // estas alturas no importa
                await _pagarSeniaRepo.marcarRecargo(user.Id, idClaseReal);
                await _pagarSeniaRepo.reducirPenalizaciones(user.Id);
            }
            
            // Se cambia estado de comprando a completo
            await _turnoRepo.SetEstadoCompleto(idClaseReal, user.Id);
            
            await _emailService.MandarMensajeTurnoReservadoCompleto(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            
            
            return Ok();
        }
        catch (Exception e) {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpGet("GetPrecio/{idClaseReal}")]
    public async Task<IActionResult> GetPrecio([FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            
            double precio = await _claseRepo.GetPrecio(idClaseReal);
            Usuario user = await _userManager.GetUserAsync(User);

            
            // En realidad, si tiene un recargo esto deberiaa ser tambien algo concurrente ya que si
            // compra dos clases al mismo tiempo, se le aplica el recargo a las dos, pero a 
            // estas alturas no importa
            if (await _pagarSeniaRepo.GetRecargo(user.Id))
                precio *= 1.25;
            
            return Ok(precio);
        }
        catch (Exception e) {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
}