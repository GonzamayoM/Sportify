using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.Security.Claims;
using System.Text;

namespace Sportify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController() : ControllerBase
    {

        public static Usuario user = new();

        [HttpPost("register")]
        public ActionResult<Usuario> Register(Usuario request)
        {
            // Retorna al usuario completo con la contraseña hasheada.
            var hashedPassword = new PasswordHasher<Usuario>()
                .HashPassword(user, request.Contrasenia);

            user.Email = request.Email;
            user.ContraseniaHash = hashedPassword;

            return Ok(user);
        }

        [HttpPost("login")]
        public ActionResult<string> Login(Usuario request) // Retorna un string -> Json web token.
        {
            if ((user.Email != request.Email) ||
             new PasswordHasher<Usuario>().verifyHashesPassword(user, user.ContraseniaHash, request.Contrasenia) == PasswordVerificationResult.Failed)
            {
                return BadRequest("El usuario o la contraseña son incorrectos");
            }

            string token = "success";
            return Ok(token);
        }

        private string CreateToken(Usuario user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configutation.GetValue<string>("AppSettings:Token")!)
            );
        }

    }
}
