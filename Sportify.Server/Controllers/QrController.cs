using System;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Repositories;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Enums;
using QRCoder;
using System.Drawing;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class QrController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly UsuarioRepo _usuarioRepo;
    private readonly ClaseRepo _claseRepo;
    public QrController(UserManager<Usuario> userManager, UsuarioRepo usuarioRepo, ClaseRepo claseRepo)
    {
        _userManager = userManager;
        _usuarioRepo = usuarioRepo;
        _claseRepo = claseRepo;
    }

    [HttpGet("validateQr")]
    public async Task<IActionResult> validateQrGeneration([FromQuery] int idClase)
    {
        try{
            Console.WriteLine("Entre a validar");
            var user = await _userManager.GetUserAsync(User);
                
            if (user == null)
            {
                return Unauthorized();
            }

            // user es un profesor
            Usuario u = _usuarioRepo.getUsuario(user.Id);
            Console.WriteLine($"User de rol: {user.Id}");
            if (u.Rol != Rol.profe)
            {
                return Unauthorized(new { message = "El usuario no es un profesor" });
            }
            Console.WriteLine("Valide el rol");
            // profesor es el asignado a la clase
            if (! await _claseRepo.isProfesorAsignado(user.Id, idClase))
            {
                return Unauthorized(new { message = "El profesor no esta asignado ha esta clase" });
            }
            Console.WriteLine("Valide el profesor asignado");
            // clase en curso
            ClaseReal cr = _claseRepo.ObtenerClaseRealPorId(idClase);
            Console.WriteLine(cr.Id);
            DateTime min = cr.Fecha.AddMinutes(-30);
            DateTime max = cr.Fecha.AddMinutes(30); 
            if (!(DateTime.Now >= min && DateTime.Now <= max))
            {
                return Unauthorized(new { message = "solo se puede generar QR en el transcurso de la clase" });
            }
            Console.WriteLine("Valide la fecha");

            return Ok();
        } catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("generar")]
    public IActionResult GenerarQr([FromQuery] string url)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(data);
        byte[] qrBytes = qrCode.GetGraphic(20);

        return File(qrBytes, "image/png");
    }
}
