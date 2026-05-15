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
using Sportify.Server.Services;


// Things to do!!!!! -> ver lo de UserManager (entenderlo y hacer mi equivalente), crear consultas (para dsp llamarlas de ahí) en el repo. 

namespace Sportify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        // Herramientas que el controller va a usar.
        private readonly UserManager<Usuario> _userManager; // Maneja usuarios (crear, eliminar, buscar, etc.). Es una funcionalidad integrada (built-in) de Microsoft.AspNetCore.Identity, que es un sistema de autenticación y autorización. Es una clase genérica, por eso se le pasa el tipo Usuario, que es la clase que representa a los usuarios en nuestra aplicación.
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
            var allowedExtensions = new[] { ".pdf", ".jpg", ".png" };
            var extension = Path.GetExtension(request.Planilla.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { message = "Formato de archivo no permitido. Solo se permiten PDF, JPG y PNG." });
            }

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
                UserName = request.Email,
                Email = request.Email,
                NombreCompleto = request.NombreCompleto,
                Planilla = request.Planilla.FileName,
                Nacimiento = request.Nacimiento,
                Genero = request.genero,
                Rol = Rol.usuario
            };

            /* Qué pasa acá con la contraseña en cuanto al hash? -> 
                ASP.NETIdentity corre el texto plano a través de un algoritmo de hash (PBKDF2 por default). Y el resultado no es la contra, sino un 'fingertip' de la misma.
                Es 'de un solo camino', no podés revertirlo para obtener la contra original. Y es distinto cada vez, incluso para la misma password (por el random mix de salt -> esto solo sucede en el registro, para el login el salt NO se genera de nuevo, se extrae del hash guardado). 
                La única manera de 'chequear' una contraseña es hashear el intento (en login) y comparar el resultado con el hash guardado. Si coinciden -> contraseña correcta. Nunca vez la original. Esto último lo hace CheckPasswordAsync
            */
            var result = await _userManager.CreateAsync(newUser, request.Contrasenia);

            if (!result.Succeeded) // Si algo salió mal retorno error.
            {
                return BadRequest(new { message = result});
            }

            try // Manejo el error del mail aparte.
            {
                await _emailService.mandarMensajeBienvenida(newUser.Email, newUser.NombreCompleto); // Mando el mail de bienvenida.
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error al enviar el email de bienvenida: {ex.Message}");
            }

            
            return Created(nameof(Register), new { message = "Usuario registrado exitosamente." });
        }
    }
}
