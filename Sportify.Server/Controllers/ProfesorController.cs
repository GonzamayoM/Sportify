using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text;
using Sportify.Server.Enums;
using Sportify.Server.Context;

using Sportify.Server.ViewModel.ProfeAuthentication;

using Sportify.Server.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Dtos;

namespace Sportify.Server.Controllers;
[ApiController]
[Route("[controller]")]
public class ProfesorController : ControllerBase
{
    private readonly UsuarioRepo _profesorRepo;
    private readonly UserManager<Usuario> _userManager; // Maneja usuarios (crear, eliminar, buscar, etc.). Es una funcionalidad integrada (built-in) de Microsoft.AspNetCore.Identity, que es un sistema de autenticación y autorización. Es una clase genérica, por eso se le pasa el tipo Usuario, que es la clase que representa a los usuarios en nuestra aplicación.
    private readonly RoleManager<IdentityRole<int>> _roleManager; // Maneja roles.
    private readonly SportifyDB _context; // Conexión a la base de datos.
    private readonly EmailService _emailService;
    private readonly IConfiguration _configuration;

    public ProfesorController(UsuarioRepo profesorRepo, UserManager<Usuario> userManager, RoleManager<IdentityRole<int>> roleManager, SportifyDB context, EmailService emailService, IConfiguration configuration)
    {
        _profesorRepo = profesorRepo;
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _configuration = configuration;
        _emailService = emailService;

    }

    [HttpPost("crear-profesor")]
    public async Task<IActionResult> CrearProfesor([FromForm] RegisterProfeVM request)
    {
        if (!ModelState.IsValid) // Si el modelo no es válido (ejemplo: falta algún campo), retorno error.
        {
            return BadRequest(new { message = "Por favor, completa todos los campos requeridos." });
        }
        // Valido que el mail no se encuentre repetido.
        var userExists = await _userManager.FindByEmailAsync(request.Email);

        if (userExists != null)
        {
            return BadRequest(new { message = "El email ya está registrado." });
        }

        // Valido que la primera contraseña coincida con la contraseña confirmada.
        if (request.Contrasenia != request.ContraseniaConfirmada)
        {
            return BadRequest(new { message = "Las contraseñas no coinciden." });
        }

        // Valido que la contraseña tenga como mínimo 6 caracteres.
        if (request.Contrasenia.Length < 6)
        {
            return BadRequest(new { message = "La contraseña debe tener al menos 6 caracteres." });
        }

        // 1. Calculamos la fecha máxima permitida para alguien de 12 años (Hoy menos 12 años)
        var fechaLimite = DateTime.Today.AddYears(-12);

        // 2. Si la fecha de nacimiento es posterior (mayor) a la fecha límite, es menor de 12 años.
        if (request.Nacimiento.Date > fechaLimite)
        {
            return BadRequest(new { message = "Debes tener al menos 12 años para registrarte." });
        }

        Usuario newUser = new Usuario
        {
            UserName = request.Email,
            Email = request.Email,
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            Nacimiento = request.Nacimiento,
            Genero = request.Genero,
            Rol = Rol.profe
        };

        var result = await _userManager.CreateAsync(newUser, request.Contrasenia);

        if (!result.Succeeded) // Si algo salió mal retorno error.
        {
            return BadRequest(new { message = result });
        }

        try // Manejo el error del mail aparte.
        {
            await _emailService.mandarMensajeBienvenida(newUser.Email, newUser.Nombre, newUser.Apellido); // Mando el mail de bienvenida.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
        }

        return Created(nameof(CrearProfesor), new { message = "Usuario registrado exitosamente." });
    }



    [HttpGet("profesores")]
    public ActionResult<List<Usuario>> GetProfesores()
    {
        try {
        var profesores = _profesorRepo.GetProfesores();
        if (profesores == null)
        {
            return NotFound(new { mensaje = "No se encontraron profesores." });
        }
        return Ok(profesores);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest(new {mensaje = ex.Message});
        }
    }
}