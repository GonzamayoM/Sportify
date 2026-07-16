using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Services;
using Sportify.Server.ViewModel;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
using Sportify.Server.ViewModel.User;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Sportify.Server.Enums;

namespace Sportify.server.controllers
{

    [ApiController]

    [Route("api/[controller]")]

    public class UsuariosController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;

        public UsuariosController(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet()]
        public async Task<IActionResult> ObtenerUsuarios([FromQuery] EstadoUsuario filtro = EstadoUsuario.activo)
        {
            
            try
            {
                // revisar como traer todos los usuarios, asi esta bien, user tiene la lista con todos
                IQueryable<Usuario> usuarios;

                if (filtro == EstadoUsuario.activo)
                {
                    usuarios = _userManager.Users
                        .Where(u => u.Rol != Rol.admin && !u.Eliminado);
                } else {
                    usuarios = _userManager.Users
                        .Where(u => u.Rol != Rol.admin && u.Eliminado);
                }

                var usuariosListar = usuarios
                    .Select(u => new UserListarVM
                    {
                        Id = u.Id,
                        Nombre = u.Nombre,
                        Apellido = u.Apellido,
                        Email = u.Email,
                        Rol = (u.Rol == Rol.profe) ? "Profesor" : "Cliente"
                    })
                    .ToList();

                return Ok(usuariosListar);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }    
    }
    
}
