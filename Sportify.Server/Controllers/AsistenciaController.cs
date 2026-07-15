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

    [HttpGet("validateCompleto")]
    public async Task<IActionResult> validateCompleto([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await _anotadoRepo.isClientePagadoCompleto(user.Id, idClase));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    [HttpGet("validateSeniado")]
    public async Task<IActionResult> validateSeniado([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await _anotadoRepo.isClienteAnotadoIndividual(user.Id, idClase));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    [HttpGet("validateReservado")]
    public async Task<IActionResult> validateReservado([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await _anotadoRepo.isClienteAnotadoMembresia(user.Id, idClase));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    // usuario ya asistio 
    [HttpGet("validateYaAsistio")]
    public async Task<IActionResult> validateYaAsistio([FromQuery] int idClase)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            if (await _claseRepo.hasUsuarioAsistido(user.Id, idClase))
            {
                return Unauthorized(new { message = "el usuario ya asistio a esta clase" });
            }

            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPut("setAsistencia/{idClase}")]
    public async Task<IActionResult> setAsistencia([FromRoute] int idClase)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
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