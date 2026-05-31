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
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Net.Cache;
using System.Reflection.Metadata.Ecma335;
using Sportify.Server.Dtos;

namespace Sportify.Controllers
{
    [Route("/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        // Herramientas que el controller va a usar.
        private readonly UserManager<Usuario> _userManager; // Maneja usuarios (crear, eliminar, buscar, etc.). Es una funcionalidad integrada (built-in) de Microsoft.AspNetCore.Identity, que es un sistema de autenticación y autorización. Es una clase genérica, por eso se le pasa el tipo Usuario, que es la clase que representa a los usuarios en nuestra aplicación.
        private readonly RoleManager<IdentityRole<int>> _roleManager; // Maneja roles.
        private readonly SportifyDB _context; // Conexión a la base de datos.
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        // Constructor del controller, se inyectan las herramientas. (Basicamente dice que cuando se cree el controller, necesita estas cosas para funcionar.)
        public AuthController(UserManager<Usuario> userManager, RoleManager<IdentityRole<int>> roleManager, SportifyDB context, EmailService emailService, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
        }

        [HttpPost("register-user")]
        public async Task<IActionResult> Register([FromForm] RegisterVM request)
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

            // Valido la extensión de la planilla.
            var allowedExtensions = new[] { ".pdf", ".jpg", ".png" };
            var extension = Path.GetExtension(request.Planilla.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { message = "Archivo no permitido. Solo se permiten PDF, PNG y JPG." });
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

            // Valido que la edad corresponda a una persona mayor de 12 años.
            var today = DateTime.Today;
            var age = today.Year - request.Nacimiento.Year;
            if (request.Nacimiento.Date > today.AddYears(-age)) // Si la fecha de nacimiento es mayor a la fecha actual menos la edad calculada, entonces no tiene la edad mínima requerida.
            {
                return BadRequest(new { message = "Debes tener al menos 12 años para registrarte." });
            }

            Usuario newUser = new Usuario
            {
                UserName = request.Email,
                Email = request.Email,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Planilla = request.Planilla.FileName,
                Nacimiento = request.Nacimiento,
                Genero = request.Genero,
                Rol = Rol.usuario
            };
            Usuario newUser2 = new Usuario
            {
                UserName = "jaureguilordaemilio@gmail.com",
                Email = "jaureguilordaemilio@gmail.com",
                Nombre = "Emilio",
                Apellido = "JaureguiLorda",
                Planilla = request.Planilla.FileName,
                Nacimiento = request.Nacimiento,
                Genero = request.Genero,
                Rol = Rol.profe
            };
            Usuario newUser3 = new Usuario
            {
                UserName = "jaureguilordaemilio24@gmail.com",
                Email = "jaureguilordaemilio24@gmail.com",
                Nombre = "Emilio20",
                Apellido = "JaureguiLorda",
                Planilla = request.Planilla.FileName,
                Nacimiento = request.Nacimiento,
                Genero = request.Genero,
                Rol = Rol.profe
            };

            /* Qué pasa acá con la contraseña en cuanto al hash? -> 
                ASP.NETIdentity corre el texto plano a través de un algoritmo de hash (PBKDF2 por default). Y el resultado no es la contra, sino un 'fingertip' de la misma.
                Es 'de un solo camino', no podés revertirlo para obtener la contra original. Y es distinto cada vez, incluso para la misma password (por el random mix de salt -> esto solo sucede en el registro, para el login el salt NO se genera de nuevo, se extrae del hash guardado). 
                La única manera de 'chequear' una contraseña es hashear el intento (en login) y comparar el resultado con el hash guardado. Si coinciden -> contraseña correcta. Nunca vez la original. Esto último lo hace CheckPasswordAsync
            */
            var result = await _userManager.CreateAsync(newUser, request.Contrasenia);
            var result2 = await _userManager.CreateAsync(newUser2, request.Contrasenia);
            var result3 = await _userManager.CreateAsync(newUser3, request.Contrasenia);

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


            return Created(nameof(Register), new { message = "Usuario registrado exitosamente." });
        }

        [HttpPost("login-user")]
        public async Task<IActionResult> Login([FromBody] LoginVM request)
        {
            if (!ModelState.IsValid) // Si el modelo no es válido (ejemplo: falta el email o la contra), retorno error.
            {
                return BadRequest(new { message = "Por favor, completa todos los campos requeridos." });
            }

            /*var user = await _userManager.FindByEmailAsync(request.Email);

            if (user != null && await _userManager.CheckPasswordAsync(user, request.Contrasenia)) // Si el usuario existe y la contraseña es correcta.
            {
                var tokenValue = await GenerateJwtToken(user); // Genero el JWT y el refresh token.

                return Ok(tokenValue); // Retorno el JWT, el refresh token y la fecha de expiración del JWT al cliente.
            }

            // Si el usuario no existe o la contra es incorrecta:
            return Unauthorized();*/

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return BadRequest(new { message = "La contraseña o el correo ingresado es incorrecto" });

            var passwordCheck = await _userManager.CheckPasswordAsync(user, request.Contrasenia);

            if (!passwordCheck)
                return BadRequest(new { message = "La contraseña o el correo ingresado es incorrecto" });

            var tokenValue = await GenerateJwtToken(user);
            return Ok(tokenValue);
        }

        private async Task<AuthResultVm> GenerateJwtToken(Usuario user)
        {
            // Armo una lista con los datos del usuario que van a viajar dentro del token.
            var authClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Rol.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Se lee la clave secreta del appsettings.json y se convierte a bytes para poder usarla para firmar el token. Es importante que esta clave sea lo suficientemente larga y segura, porque es la que protege la integridad del token. Si alguien tiene esta clave, puede generar tokens válidos sin necesidad de autenticarse.
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));

            // Crear el token, construyo el JWT con toda la info. (quién lo emite, para quién es, cuándo expira, los claims y cómo está firmado).
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"], // Quién emitió el token (Ejemplo: "Issuer":"Sportify.Server" en el appsettings.json).
                audience: _configuration["JWT:Audience"], // A quién está destinado el token, osea, mi cliente (la app frontend) (Ejemplo: "Audience":"Sportify.Client" en el appsettings.json).
                expires: DateTime.Now.AddMinutes(30), 
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256) // Es decirle al token "firmate con esta clave, usando este algotitmo".
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token); // Es el token en formato string, listo para ser enviado al cliente.

            var refreshToken = new RefreshToken()
            {
                JwtId = token.Id, // El Id del JWT al que corresponde este refresh token, para poder invalidar el refresh token si el JWT es invalidado.
                UserId = user.Id, // El Id del usuario al que pertenece este refresh token, para poder linkearlo con el usuario.
                Token = GenerateRefreshToken(), // El refresh token en sí, que es un string aleatorio.
                DateAdded = DateTime.Now,
                DateExpire = DateTime.Now.AddMonths(6) // Para testing, después se cambia.
            };

            // Guardarlo en la bd; se guarda el refresh token en la bd para poder validarlo dsp cuando el JWT expire.
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();

            // Armo la respuesta que se va a enviar al cliente, que incluye el JWT, el refresh token y la fecha de expiración del JWT.
            var response = new AuthResultVm()
            {
                Token = jwtToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = token.ValidTo
            };

            return response;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        [HttpPost("refresh-user")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequestDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { message = "El Refresh Token es requerido." });
            }

            // Busca si el refreshToken está en la bd.
            var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

            if (storedToken == null)
            {
                return Unauthorized(new { message = "Refresh Token no encontrado." });
            }

            // Validamos si el refresh token ya expiró.
            if (storedToken.DateExpire < DateTime.Now)
            {
                _context.RefreshTokens.Remove(storedToken);
                await _context.SaveChangesAsync();
                return Unauthorized(new { message = "Refresh Token expirado." });
            }

            // Busca al user dueño del token usado en el UserManager.
            var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());
            if (user == null)
            {
                return Unauthorized(new { mesage = "Usuario no encontrado." });
            }

            // Si todo es válido, se genera un nuevo JWT y un nuevo refresh token, se guarda el nuevo refresh token en la bd y se borra el refresh token viejo.
            _context.RefreshTokens.Remove(storedToken);
            await _context.SaveChangesAsync();

            var tokenValue = await GenerateJwtToken(user);

            // Se lo devoilvemos a React con un Http 200 Ok.
            return Ok(tokenValue);
        }

        [HttpPost("logout-user")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { message = "El Refresh Token es requerido para cerrar sesión." });
            }

            // Buscar el token en la bd.
            var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);
            if (storedToken == null)
            {
                return BadRequest(new { message = "Refresh Token no encontrado." });
            }
            else
            {
                // Eliminar el token de la bd para invalidarlo.
                _context.RefreshTokens.Remove(storedToken);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Sesión cerrada exitosamente." });
            }
        }
    }
    
}
