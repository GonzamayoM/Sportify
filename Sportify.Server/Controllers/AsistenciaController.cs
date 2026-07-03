using System;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Repositories;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Enums;


namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class AsistenciaController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly AnotadosRepo _anotadoRepo;
    private readonly ClaseRepo _claseRepo;
    public AsistenciaController(UserManager<Usuario> userManager, AnotadosRepo anotadoRepo, ClaseRepo claseRepo)
    {
        _userManager = userManager;
        _anotadoRepo = anotadoRepo;
        _claseRepo = claseRepo;
    }

    [HttpGet("validateAsistencia")]
    public async Task<IActionResult> validateAsistencia([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            // usuario esta en la clase
            if (! await _anotadoRepo.isClienteAnotado(user.Id, idClase))
            {
                return Unauthorized(new { message = "El usuario no esta anotado a la clase" });
            }

            // usuario esta totalmente abonado 
            if (! await _claseRepo.isUsuarioAbonado(user.Id, idClase))
            {
                return Unauthorized(new { message = "El usuario no abono la clase al completo" });
            }

            // marcar asistencia 
            await _claseRepo.setearAsistencia(user.Id, idClase);

            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
}