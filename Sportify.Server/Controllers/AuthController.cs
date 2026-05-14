using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.Security.Claims;
using System.Text;
using Sportify.Server.Enums;
using Sportify.Server.Context;
using Sportify.Server.ViewModel.Authentication;


namespace Sportify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        // Herramientas que el controller va a usar.
        private readonly UserManager<Usuario> _userManager; // Maneja usuarios (crear, eliminar, buscar, etc.)
        private readonly RoleManager<IdentityRole> _roleManager; // Maneja roles.
        private readonly SportifyDB _context; // Conexión a la base de datos.
        private readonly EmailService _emailService;

        // Constructor del controller, se inyectan las herramientas. (Basicamente dice que cuando se cree el controller, necesita estas cosas para funcionar.)
        public AuthController(UserManager<Usuario> userManager, RoleManager<IdentityRole> roleManager, SportifyDB context, EmailService emailService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("register-user")]
        public async Task<IActionResult> Register([FromForm] RegisterVM request)
        {
            // Valido que el mail no se encuentre repetido.
            var userExists = await _userManager.FindByEmailAsync(request.Email);

            if (userExists != null)
            {
                return BadRequest(new { message = "El email ya está registrado." });
            }

            // Valido la extensión de la planilla.
            /*var allowedExtensions = new[] { ".pdf", ".jpg", ".png" };
            var extension = Path.GetExtension(request.Planilla.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { message = "Formato de archivo no permitido. Solo se permiten PDF, JPG y PNG." });
            }*/

            // Valido que la primera contraseña coincida con la contraseña confirmada.
            if (request.Contrasenia != request.ContraseniaConfirmada)
            {
                return BadRequest(new { message = "Las contraseñas ingresadas no coinciden." });
            }

            // Valido que la contraseña tenga como mínimo 6 caracteres.
            if (request.Contrasenia.Length < 6)
            {
                return BadRequest(new { message = "La contraseña debe tener al menos 6 caracteres." });
            }

            // Valido que la edad corresponda a una persona mayor de 12 años.
            var today = DateTime.Today;
            var age = today.Year - request.Nacimiento.Year;
            if (age < 12)
            {
                return BadRequest(new { message = "Debes tener al menos 12 años para registrarte." });
            }

            Usuario newUser = new Usuario
            {
                Email = request.Email,
                NombreCompleto = request.NombreCompleto,
                //Planilla = request.Planilla.FileName,
                Nacimiento = request.Nacimiento,
                Genero = request.genero,
                Rol = Rol.usuario
            };

            var result = await _userManager.CreateAsync(newUser, request.Contrasenia);

            if (!result.Succeeded) // Si algo salió mal retorno error.
            {
                return BadRequest(new { message = "Error al crear el usuario." });
            }
            
            await _emailService.mandarMensajeBienvenida(newUser.Email, newUser.NombreCompleto); // Mando el mail de bienvenida.
            return Created(nameof(Register), new { message = "Usuario registrado exitosamente." });
        }
    }
}
