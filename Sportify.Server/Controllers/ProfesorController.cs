using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text;
using Sportify.Server.Enums;
using Sportify.Server.Context;

using Sportify.Server.ViewModel.ProfeAuthentication;
using Sportify.Server.ViewModel.Profe;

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
        string contra = GenerarContraseniaRandom();

        if (!ModelState.IsValid)
        {
            // Esto captura el error específico de cada campo
            var errores = ModelState.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).FirstOrDefault()
            );
            return BadRequest(new { message = "Validación fallida", detalles = errores });
        }

        // Valido que el mail no se encuentre repetido.
        var userExists = await _userManager.FindByEmailAsync(request.Email);

        if (userExists != null)
        {
            return BadRequest(new { message = "El email ya está registrado." });
        }

        // 1. Calculamos la fecha máxima permitida para alguien de 18 años (Hoy menos 18 años)
        var fechaLimite = DateTime.Today.AddYears(-18);

        // 2. Si la fecha de nacimiento es posterior (mayor) a la fecha límite, es menor de 18 años.
        if (request.Nacimiento.Date > fechaLimite)
        {
            return BadRequest(new { message = "El profesor a registrar debe ser mayor de edad." });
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

        var result = await _userManager.CreateAsync(newUser, contra);

        if (!result.Succeeded) // Si algo salió mal retorno error.
        {
            return BadRequest(new { message = result });
        }

        try // Manejo el error del mail aparte.
        {
            await _emailService.mandarMensajeBienvenidaProfe(newUser.Email, newUser.Nombre, newUser.Apellido, contra); // Mando el mail de bienvenida.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
        }

        return Created(nameof(CrearProfesor), new { message = "Usuario registrado exitosamente." });
    }

    private string GenerarContraseniaRandom(int longitud = 6)
    {
        const string mayus = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string minus = "abcdefghijkmnpqrstuvwxyz";
        const string numeros = "23456789";
        const string simbolos = "!@#$%?";

        var random = RandomNumberGenerator.Create();
        var todos = mayus + minus + numeros + simbolos;

        var chars = new char[longitud];
        var bytes = new byte[longitud];
        random.GetBytes(bytes);

        // Aseguramos al menos uno de cada tipo (para cumplir requisitos de Identity)
        chars[0] = mayus[bytes[0] % mayus.Length];
        chars[1] = minus[bytes[1] % minus.Length];
        chars[2] = numeros[bytes[2] % numeros.Length];
        chars[3] = simbolos[bytes[3] % simbolos.Length];

        for (int i = 4; i < longitud; i++)
            chars[i] = todos[bytes[i] % todos.Length];

        // Mezclamos para que no siempre arranque igual
        return new string(chars.OrderBy(_ => Guid.NewGuid()).ToArray());
    }



    [HttpGet("profesores")]
    public ActionResult<List<Usuario>> GetProfesores()
    {
        try
        {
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
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    //Voy con el perfil del profe----------------------------------------------------------------------------------------------
    [HttpGet("perfil-profe")]
    public async Task<IActionResult> VerPerfil()
    {
        try
        {
            var profe = await _userManager.GetUserAsync(User);

            if (profe == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            var perfil = new ProfeReadVM
            {
                Email = profe.Email,
                Nombre = profe.Nombre,
                Apellido = profe.Apellido,
                Nacimiento = profe.Nacimiento,
                Rol = profe.Rol.ToString(),
                Genero = profe.Genero.ToString()
            };

            return Ok(perfil);
        }
        catch (Exception e)
        {
            return StatusCode(500, new { mensaje = e.Message });
        }
    }

    [HttpPut("nombre-apellido-profe")]
    public async Task<IActionResult> EditarUsuarioNombreYApellido([FromBody] ProfeEditVM profeEditVM)
    {
        try
        {
            var profe = await _userManager.GetUserAsync(User);

            if (profe == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            //caso en el que los dos sean vacios
            if (string.IsNullOrWhiteSpace(profeEditVM.Nombre) || string.IsNullOrWhiteSpace(profeEditVM.Apellido))
            {
                return BadRequest(new { mensaje = "El nombre y el apellido no pueden estar vacios" });
            }
            profe.Nombre = profeEditVM.Nombre;

            profe.Apellido = profeEditVM.Apellido;

            var resultadoUpdate = await _userManager.UpdateAsync(profe);

            if (resultadoUpdate.Succeeded)
            {
                return Ok(new { mensaje = "Usuario actualizado correctamente" });
            }
            else
            {
                var errores = resultadoUpdate.Errors.Select(e => e.Description);
                return BadRequest(new { mensaje = "Error al actualizar usuario", errores });
            }

        }
        catch (Exception e)
        {
            return StatusCode(500, new { mensaje = e.Message });
        }
    }    
    
    [HttpPut("contrasenia-profe")]
        public async Task<IActionResult> EditarUsuarioContrasenia([FromBody] ProfeEditVM profeEditVM)
        {
            try {
                var profe = await _userManager.GetUserAsync(User);

                if (profe == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                if (string.IsNullOrWhiteSpace(profeEditVM.ContraseniaNueva) || 
                    string.IsNullOrWhiteSpace(profeEditVM.ContraseniaRepetir))
                {
                    return BadRequest(new { mensaje = "Todos los campos son obligatorios" });
                }

                if(profeEditVM.ContraseniaNueva.Length < 6)
                {
                    return BadRequest(new { mensaje = "La contraseña debe tener al menos 6 caracteres" });
                }

                if (profeEditVM.ContraseniaNueva != profeEditVM.ContraseniaRepetir)
                {
                    return BadRequest(new { mensaje = "Las nuevas contraseñas ingresadas no coinciden" });
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(profe);

                var result = await _userManager.ResetPasswordAsync(
                    profe,
                    token,
                    profeEditVM.ContraseniaNueva
                );

                if (result.Succeeded)
                {
                    return Ok(new { mensaje = "Contraseña actualizada correctamente" });
                } else {
                    var errores = result.Errors.Select(e => e.Description);
                    return BadRequest(new { mensaje = "Error al actualizar contraseña", errores });
                }
            } catch(Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }
}