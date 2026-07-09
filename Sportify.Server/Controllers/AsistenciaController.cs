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

    [HttpGet("validateAnotado")]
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
                return Unauthorized(new { message = "usuario no inscripto a la clase" });
            }

            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    [HttpGet("validateAbonado")]
    public async Task<IActionResult> validateAbonado([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            // usuario esta totalmente abonado 
            if (! await _claseRepo.isUsuarioAbonado(user.Id, idClase))
            {
                return Unauthorized(new { message = "la clase no fue abonada completamente" });
            }
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    // usuario ya asistio 
    /*[HttpGet("validateExtra")]
    public async Task<IActionResult> validateExtra([FromQuery] int idClase)
    {
        
    }*/

    [HttpPut("setAsistencia/{idClaseReal}")]
    public async Task<IActionResult> setAsistencia([FromRoute] int idClaseReal)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            // marcar asistencia 
            await _claseRepo.setearAsistencia(user.Id, idClaseReal);
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        } 
    }
}