using System;
using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Controllers.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarSeniaHelperController : ControllerBase
{
    // me van a pasar el id de la clase real

    // imaginate que PagarRestoPaymentService se llama PagarPaymentService y es usado por senia y resto
    private readonly PagarRestoPaymentService _pagarPaymentService;
    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly UserManager<Usuario> _userManager;

    public PagarSeniaHelperController(PagarRestoPaymentService pagarPaymentService, UserManager<Usuario> userManager, PagarSeniaRepo pagarSeniaRepo)
    {
        _pagarPaymentService = pagarPaymentService;
        _userManager = userManager;
        _pagarSeniaRepo = pagarSeniaRepo;
    }

    // cuando el pago del senias se realize correctamente, se ejecuta este metodo
    // basicamente setea todos los bools "Seniado" en true
    [HttpPost("success")]
    public async Task<IActionResult> OnSuccess([FromBody] List<int> claseRealIds)
    {
        try {
            Console.WriteLine(claseRealIds.Count);
            await _pagarPaymentService.OnSuccessSeniaAsync(claseRealIds);
            return Ok();
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("failNormal")]
    public async Task<IActionResult> OnFailNormal([FromBody] List<int> claseRealIds)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            await _pagarPaymentService.OnFailSeniaAsync(claseRealIds, user.Id);
            return Ok();
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    }

    
    // Si ponemos authorize sacmos el error de notfound
    [HttpGet("cupon")]
    public async Task<IActionResult> HasCupon()
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
        
            return user == null ? NotFound("El usuario no existe en el sistema") : Ok(await _pagarSeniaRepo.HasUsuarioCupon(user.Id));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, e.Message);
        }
    }
}