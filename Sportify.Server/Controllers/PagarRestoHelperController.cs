using System;
using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarRestoHelperController : ControllerBase
{
    private readonly PagarRestoRepo _pagarRestoRepo;

    public PagarRestoHelperController(PagarRestoRepo pagarRestoRepo)
    {
        _pagarRestoRepo = pagarRestoRepo;
    }
    
    // cuando el pago del resto se realize correctamente, se ejecuta este metodo
    // basicamente setea todos los bools "Pagada" en true
    [HttpPost]
    public async Task<IActionResult> OnSuccess([FromBody] List<int> clasesHistorialIds)
    {
        await _pagarRestoRepo.SetClasesPagadas(clasesHistorialIds);

        return Ok();
    }
    // cuando el pago del resto no se realiza correctamente, se ejecuta este metodo
    [HttpPost]
    public IActionResult OnFail()
    {
        return Ok();
    }


    [HttpGet]
    public IActionResult getPrecioAPagar([FromQuery] List<int> clasesHistorialIds)
    {
        double precio = _pagarRestoRepo.GetPrecioClases(clasesHistorialIds);

        if (precio <= 0)
            return NotFound();

        return Ok(precio);
    }
}