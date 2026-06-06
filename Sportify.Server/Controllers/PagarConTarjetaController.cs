using System;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;


// TODO:
// La page deberia recibir monto a pagar y que se va a pagar (un string diciendo que)
// ademas de dos funciones, una para lo que pasa al pagar y otra para lo que pasa al cancelar o cuando se termina el tiempo
// hay un tiempo limite de 10 minutos para pagar

[ApiController]
[Route("[controller]")]
public class PagarConTarjetaController : ControllerBase
{
    private readonly PagarConTarjetaRepo _pagarConTarjetaRepo;

    public PagarConTarjetaController(PagarConTarjetaRepo pagarConTarjetaRepo)
    {
        _pagarConTarjetaRepo = pagarConTarjetaRepo;
    }

    [HttpPost("pagar")]
    public IActionResult RealizarPago([FromBody] PagoTarjetaDto dto)
    {
        try
        {
            // chequea datos de tarjeta 
            int idTarjeta = _pagarConTarjetaRepo.GetIdTarjeta(dto);
            if (idTarjeta == 0) return NotFound(new {message = "Los datos ingresados no pertenecen a ninguna tarjeta registrada"});
            
            // la tarjeta vence a fin de mes
            DateTime fechaExp = _pagarConTarjetaRepo.GetExpDate(idTarjeta); 
            DateTime vencimientoReal = new DateTime(fechaExp.Year, fechaExp.Month, 1).AddMonths(1);

            if (DateTime.Today >= vencimientoReal)
            {
                return BadRequest(new { message = "Tarjeta de credito expirada" });
            }

            // chequea fondos suficientes 
            double fondos = _pagarConTarjetaRepo.GetFondosTarjeta(idTarjeta);
            if (fondos < dto.Monto) return BadRequest(new { message = "Fondos insuficientes en la tarjeta de credito" });

            // chequea que la tarjeta no haya expirado
            if (_pagarConTarjetaRepo.TarjetaExpirada(idTarjeta)) return BadRequest(new { message = "La tarjeta de credito ha expirado" });

            return Ok(new { message = "Pago realizado con exito" });
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("descontarMonto")]
    public 
    IActionResult DescontarMonto([FromBody] PagoTarjetaDto dto)
    {
        try
        {
            _pagarConTarjetaRepo.DescontarMonto(dto);
            return Ok();
        }catch(Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

}
