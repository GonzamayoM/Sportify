using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.Security.Claims;
using System.Text;
using Sportify.Server.Enums;
using Sportify.Server.Context;

namespace Sportify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController() : ControllerBase
    {
        // Herramientas que el controller va a usar.
        private readonly UserManager<Usuario> _userManager; // Maneja usuarios (crear, eliminar, buscar, etc.)
        private readonly RoleManager<Rol> _roleManager; // Maneja roles.
        private readonly Context _context; // Conexión a la base de datos.
                                           //private readonly IConfiguration _configuration;

        // Constructor del controller, se inyectan las herramientas. (Basicamente dice que cuando se cree el controller, necesita estas cosas para funcionar.)
        public AuthController(UserManager<Usuario> userManager, RoleManager<Rol> roleManager, Context context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }
    }
}
