using System;
using Sportify.Server.Models;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Controllers.DTOs;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarRestoHelperController : ControllerBase
{
    private readonly PagarRestoPaymentService _pagarRestoPaymentService;
    private const double recargoPorcentaje = 0.25;

    public PagarRestoHelperController(PagarRestoPaymentService pagarRestoPaymentService)
    {
        _pagarRestoPaymentService = pagarRestoPaymentService;
    }
    
    // cuando el pago del resto se realize correctamente, se ejecuta este metodo
    // basicamente setea todos los bools "Pagada" en true
    [HttpPost("success")]
    public async Task<IActionResult> OnSuccess([FromBody] List<int> claseRealIds)
    {
        try {
            await _pagarRestoPaymentService.OnSuccessAsync(claseRealIds);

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
    public IActionResult GetPaymentStatus([FromQuery] string preferenceId)
    {
        try {
            var status = _pagarRestoPaymentService.GetPreferenceStatus(preferenceId);
            return Ok(new { status });
        } catch (Exception e){
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }


    [HttpGet("precio")]
    public IActionResult getPrecioAPagar([FromQuery] int[] claseRealIds, [FromQuery] int userId)
    {
        try {
            Console.WriteLine("osea que aca llega como minimo: " + claseRealIds.Length);
            Console.WriteLine("osea que aca llega como minimo 2: " + userId);
            double precio = _pagarRestoPaymentService.GetPrecioClases(claseRealIds);

            if (precio <= 0)
                return NotFound();

            precio = precio/2;
            // no existen los descuentos no? al menos no estan en la base de datos
            //bool descuento = _pagarRestoRepo.GetDescuento();

            // obtiene si el usuario tiene recargo o no 
            bool recargo = _pagarRestoPaymentService.GetRecargo(userId);

            if (recargo) precio += precio * recargoPorcentaje;

            return Ok(precio);
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
}