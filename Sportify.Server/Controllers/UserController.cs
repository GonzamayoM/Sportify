using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Services;
using Sportify.Server.ViewModel;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
using Sportify.Server.ViewModel.User;
using System.Security.Claims;
using Sportify.Server.Context;

//de la planilla
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;



namespace Sportify.server.controllers
{
    [ApiController]

    [Route("api/[controller]")]
    
    public class UserController : ControllerBase
    {
    
        private readonly UserManager<Usuario> _userManager;
        private readonly SportifyDB _context;

        public UserController(UserManager<Usuario> userManager, SportifyDB context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet("perfil")]
        public async Task<IActionResult> VerPerfil()
        {
            try 
            {
                /*
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                // como manejo la planilla? donde estamos guardando la url a la imagen?
                */
                int usuarioId = 2; // HARDCODEADO SOLO PARA TEST

                var usuario = await _context.Usuarios.FindAsync(usuarioId);

                if(usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                var perfil = new UserReadVM
                {
                    Email = usuario.Email,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Planilla = usuario.Planilla,
                    Nacimiento = usuario.Nacimiento,
                    Rol = usuario.Rol.ToString(),
                    Genero = usuario.Genero.ToString()
                };

                return Ok(perfil);
            }
            catch (Exception ex) //ir viendo como se devuelve el mensaje de error y modificarlo
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener perfil",
                    error = ex.Message
                });
            }
            
        }

        // porque los administrador tienen que proporcionar toda esa informacion????? la ficha
        // Hacer la ficha opcional

        [HttpPut("nombre-apellido")]
        public async Task<IActionResult> EditarUsuarioNombreYApellido([FromBody] UserEditVM userEditVM)
        {
            // var usuario = await _context.Usuarios.FindAsync(id);
            var usuario = await _userManager.GetUserAsync(User);

            if(usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            //caso en el que los dos sean vacios

            if(!string.IsNullOrWhiteSpace(userEditVM.Nombre))
            {
                if(userEditVM.Nombre == usuario.Nombre)
                {
                    return BadRequest(new { mensaje = "El nuevo nombre no puede ser igual al actual" });
                }
                usuario.Nombre = userEditVM.Nombre;
            }

            if(!string.IsNullOrWhiteSpace(userEditVM.Apellido))
            {
                if(userEditVM.Apellido == usuario.Apellido)
                {
                    return BadRequest(new { mensaje = "El nuevo apellido no puede ser igual al actual" });
                }
                usuario.Apellido = userEditVM.Apellido;
            }

            var resultadoUpdate = await _userManager.UpdateAsync(usuario);

            if (!resultadoUpdate.Succeeded)
            {
                var errores = resultadoUpdate.Errors.Select(e => e.Description);

                return BadRequest(new { mensaje = "Error al actualizar usuario", errores });
            }

            return Ok(new { mensaje = "Usuario actualizado correctamente" });

        }

        [HttpPut("contrasenia")]
        public async Task<IActionResult> EditarUsuarioContrasenia([FromBody] UserEditVM userEditVM)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            if (string.IsNullOrWhiteSpace(userEditVM.ContraseniaActual) || 
                string.IsNullOrWhiteSpace(userEditVM.ContraseniaNueva) || 
                string.IsNullOrWhiteSpace(userEditVM.ContraseniaRepetir))
            {
                return BadRequest(new { mensaje = "Todos los campos de contraseña son obligatorios" });
            }

            var passwordCheck = await _userManager.CheckPasswordAsync(usuario, userEditVM.ContraseniaActual);

            if(!passwordCheck)
            {
                return BadRequest(new { mensaje = "Contraseña actual incorrecta" });
            }

            if(userEditVM.ContraseniaNueva == userEditVM.ContraseniaActual)
            {
                return BadRequest(new { mensaje = "La nueva contraseña no puede ser igual a la actual" });
            }

            if(userEditVM.ContraseniaNueva.Length < 6)
            {
                return BadRequest(new { mensaje = "La contraseña debe tener al menos 6 caracteres" });
            }

            if (userEditVM.ContraseniaNueva != userEditVM.ContraseniaRepetir)
            {
                return BadRequest(new { mensaje = "La nueva contraseña y la repetición no coinciden" });
            }

            var resultadoCambio = await _userManager.ChangePasswordAsync(usuario, userEditVM.ContraseniaActual, userEditVM.ContraseniaNueva);

            if (!resultadoCambio.Succeeded)
            {
                var errores = resultadoCambio.Errors.Select(e => e.Description);
                return BadRequest(new { mensaje = "Error al cambiar contraseña", errores });
            }

            return Ok(new { mensaje = "Contraseña actualizada correctamente" });
        }


        [HttpPut("planilla")]
        // ver como es el tema de IFormFile y el tema de subir la imagen a algun lado
        // pongo lo de eliminar la vieja?
        // poner en program.cs para que funcione app.UseStaticFiles(); antes de authorization
        public async Task<IActionResult> EditarUsuarioPlanilla([FromForm] IFormFile planilla)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            // esto servira de algo?
            if (planilla == null || planilla.Length == 0)
            {
                return BadRequest(new { mensaje = "Archivo de planilla es obligatorio" });
            }

            // Valido la extensión de la planilla.
            var allowedExtensions = new[] { ".pdf", ".jpg", ".png" };
            var extension = Path.GetExtension(planilla.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { mensaje = "Formato de archivo no permitido. Solo se permiten PDF, JPG y PNG." });
            }
            // usuario.Planilla = planilla.FileName; // Esto es solo un placeholder creo
            // Crear nombre único
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";

            // Ruta carpeta
            var carpeta = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "planillas"
            );

            // Crear carpeta si no existe
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            // Ruta final archivo
            var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            // Guardar archivo
            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await planilla.CopyToAsync(stream);
            }

            // Guardar URL en DB
            usuario.Planilla = $"/uploads/planillas/{nombreArchivo}";

            var resultadoUpdate = await _userManager.UpdateAsync(usuario);

            if (!resultadoUpdate.Succeeded)
            {
                var errores = resultadoUpdate.Errors.Select(e => e.Description);

                return BadRequest(new { mensaje = "Error al actualizar planilla", errores });
            }
            return Ok(new
            {
                mensaje = "Planilla actualizada correctamente",
                archivo = usuario.Planilla
            });
                    
        }
    }
}
