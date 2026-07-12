using System;
using Sportify.Server.Models;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Controllers.DTOs;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Repositories;
namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarRestoHelperController : ControllerBase
{
    private readonly PagarRestoPaymentService _pagarRestoPaymentService;
    private const double recargoPorcentaje = 0.25;
    private readonly UserManager<Usuario> _userManager;
    private readonly PagarRestoRepo _pagarRestoRepo;
    private readonly EmailService _emailService;

    public PagarRestoHelperController(PagarRestoPaymentService pagarRestoPaymentService, UserManager<Usuario> userManager, PagarRestoRepo pagarRestoRepo, EmailService emailService)
    {
        _pagarRestoPaymentService = pagarRestoPaymentService;
        _userManager = userManager;
        _pagarRestoRepo = pagarRestoRepo;
        _emailService = emailService;
    }
    
    // cuando el pago del resto se realize correctamente, se ejecuta este metodo
    // basicamente setea todos los enums de EstadoInscripcion en completo
    [HttpPost("success")]
    public async Task<IActionResult> OnSuccess([FromBody] List<int> claseRealIds)
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            await _pagarRestoPaymentService.OnSuccessAsync(claseRealIds, user.Id);

            // obtiene clases en base a la lista recivida 
            List<ClaseReal> clases = await _pagarRestoRepo.GetClases(claseRealIds);
            // envia email
            await _emailService.MandarMensajePagoRestoCorrecto(user.Email, user.Nombre, user.Apellido, clases);

            return Ok();
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("failNormal")]
    public async Task<IActionResult> OnFailNormal()
    {
        return Ok();
    }
    // cuando el pago del resto no se realiza correctamente, se ejecuta este metodo
    // esto se ejecuta especificamente cuando hay timeout en pagar con mp (es lo mismo para pago de resto
    // y pago de seña)
    [HttpPost("fail")]
    public async Task<IActionResult> OnFail([FromBody] MarkPreferenceIgnoredDto dto)
    {
        try {
            await _pagarRestoPaymentService.OnFailAsync(dto.PreferenceId);
            return Ok();
        } catch (Exception e){
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("payment-status")]
    public async Task<IActionResult> GetPaymentStatus([FromQuery] string preferenceId)
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var status = _pagarRestoPaymentService.GetCurrentUserPaymentStatus(user.Id);
            if (status == "pending")
            {
                status = _pagarRestoPaymentService.GetPreferenceStatus(preferenceId);
            }

            Console.WriteLine("Estatus: "+status);
            return Ok(new { status });
        } catch (Exception e){
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }


    [HttpGet("precio")]
    public async Task<IActionResult> getPrecioAPagar([FromQuery] int[] claseRealIds)
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }
            
            double precio = _pagarRestoPaymentService.GetPrecioClases(claseRealIds);

            if (precio <= 0)
                return NotFound();

            precio = precio/2;
            // no existen los descuentos no? al menos no estan en la base de datos
            //bool descuento = _pagarRestoRepo.GetDescuento();

            Console.WriteLine("LLEGUE ACA WATFGWOJO333333333333333333333333333333W");
            // obtiene si el usuario tiene recargo o no 
            //bool recargo = _pagarRestoPaymentService.GetRecargo(user.Id);

            Console.WriteLine("LLEGUE ACA WATFGWOJOW");
            if (false) precio += precio * recargoPorcentaje;

            return Ok(precio);
        } catch (Exception e)
        {
            Console.WriteLine("GRANEROROR "+e.Message);
            return StatusCode(500, new { message = e.Message });
        }
    }
}