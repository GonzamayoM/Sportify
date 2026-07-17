using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
using Sportify.Server.ViewModel.User;
using Sportify.Server.ViewModel.Clases;
using Sportify.Server.Enums;
using Sportify.Server.Context;
using Microsoft.EntityFrameworkCore;
//de la planilla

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
                var usuario = await _userManager.GetUserAsync(User);
                
                // como manejo la planilla? donde estamos guardando la url a la imagen?
                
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
            } catch (Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
            
        }

        // porque los administrador tienen que proporcionar toda esa informacion????? la ficha
        // Hacer la ficha opcional
        [HttpPut("nombre-apellido")]
        public async Task<IActionResult> EditarUsuarioNombreYApellido([FromBody] UserEditVM userEditVM)
        {
            try{
                var usuario = await _userManager.GetUserAsync(User);

                if(usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                //caso en el que los dos sean vacios
                if(string.IsNullOrWhiteSpace(userEditVM.Nombre) || string.IsNullOrWhiteSpace(userEditVM.Apellido))
                {
                    return BadRequest(new { mensaje = "El nombre y el apellido no pueden estar vacios" });
                }
                usuario.Nombre = userEditVM.Nombre;
                
                usuario.Apellido = userEditVM.Apellido;

                var resultadoUpdate = await _userManager.UpdateAsync(usuario);

                if (resultadoUpdate.Succeeded)
                {
                    return Ok(new { mensaje = "Usuario actualizado correctamente" });                    
                } else {
                    var errores = resultadoUpdate.Errors.Select(e => e.Description);
                    return BadRequest(new { mensaje = "Error al actualizar usuario", errores });
                }

            } catch(Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
            

        }

        [HttpPut("contrasenia")]
        public async Task<IActionResult> EditarUsuarioContrasenia([FromBody] UserEditVM userEditVM)
        {
            try {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                if (string.IsNullOrWhiteSpace(userEditVM.ContraseniaNueva) || 
                    string.IsNullOrWhiteSpace(userEditVM.ContraseniaRepetir))
                {
                    return BadRequest(new { mensaje = "Todos los campos son obligatorios" });
                }

                // modificar todo esto
                /*var passwordCheck = await _userManager.CheckPasswordAsync(usuario, userEditVM.ContraseniaActual);

                if(!passwordCheck)
                {
                    return BadRequest(new { mensaje = "La contraseña actual no es correcta" });
                }
                */
                if(userEditVM.ContraseniaNueva.Length < 6)
                {
                    return BadRequest(new { mensaje = "La contraseña debe tener al menos 6 caracteres" });
                }

                if (userEditVM.ContraseniaNueva != userEditVM.ContraseniaRepetir)
                {
                    return BadRequest(new { mensaje = "Las nuevas contraseñas ingresadas no coinciden" });
                }

            // var resultadoCambio = await _userManager.ChangePasswordAsync(usuario, userEditVM.ContraseniaActual, userEditVM.ContraseniaNueva);

                var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);

                var result = await _userManager.ResetPasswordAsync(
                    usuario,
                    token,
                    userEditVM.ContraseniaNueva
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

        [HttpPut("planilla")]
        // ver como es el tema de IFormFile y el tema de subir la imagen a algun lado
        // pongo lo de eliminar la vieja?
        // poner en program.cs para que funcione app.UseStaticFiles(); antes de authorization
        public async Task<IActionResult> EditarUsuarioPlanilla([FromForm] IFormFile planilla)
        {
            try {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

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

                if (resultadoUpdate.Succeeded)
                {
                    return Ok(new { mensaje = "Planilla actualizada correctamente", planilla = usuario.Planilla });
                } else {
                    var errores = resultadoUpdate.Errors.Select(e => e.Description);
                    return BadRequest(new { mensaje = "Error al actualizar planilla", errores });
                }
            } catch(Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }

        [HttpGet("historial-clases")]
        public async Task<IActionResult> ObtenerHistorial([FromQuery] EstadoHistorial filtro = EstadoHistorial.Todas) {
            try {
                var usuario = await _userManager.GetUserAsync(User);
                
                if (usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }


                switch (filtro)
                {
                    case EstadoHistorial.Proximas:
                        var programadas = await _context.Anotados
                        .Include(a => a.Clase)
                            .ThenInclude(c => c.ClaseCronograma)
                        .Where(a =>
                            a.UsuarioId == usuario.Id &&
                            !a.Cancelado &&
                            a.Clase != null &&
                            !a.Clase.Cancelado &&
                            a.Clase.Fecha > DateTime.Now)
                        .OrderBy(h => h.Clase!.Fecha)
                        .Select(h => new ClaseHistorialVM
                        {
                            Id = h.Id,
                            NombreActividad = h.Clase.NombreActividad,
                            Estado = "programada",
                            Descripcion = h.Clase.Descripcion,
                            Fecha = h.Clase.Fecha,
                            Hora = h.Clase.ClaseCronograma.Hora,
                            Precio = h.Clase.Precio
                        })
                        .ToListAsync();
                        return Ok(programadas);

                    case EstadoHistorial.Finalizadas:
                        var clasesUser = await _context.ClaseHistorial
                        .Include(h => h.Clase)
                            .ThenInclude(c => c.ClaseCronograma)
                        .Where(h => 
                            h.UsuarioId == usuario.Id &&
                            h.Clase != null &&
                            !h.Clase.Cancelado &&
                            h.Clase.Fecha <= DateTime.Now)
                        .OrderBy(h => h.Clase!.Fecha)
                        .Select(h => new ClaseHistorialVM
                        {
                            Id = h.Id,
                            NombreActividad = h.Clase.NombreActividad,
                            Estado = "finalizada",
                            Descripcion = h.Clase.Descripcion,
                            Fecha = h.Clase.Fecha,
                            Hora = h.Clase.ClaseCronograma.Hora,
                            Precio = h.Clase.Precio,
                            Asistio = h.Asistio
                        })
                        .ToListAsync();
                        return Ok(clasesUser);
                    default:
                        return BadRequest(new { mensaje = "Filtro inválido" });
                }
            } catch (Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
            
        }

        [HttpGet("clases-faltadas-recargo")]
        public async Task<IActionResult> ObtenerClasesFaltadasYRecargo() {
            try {
                var usuario = await _userManager.GetUserAsync(User);

                if (usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                var datosUser = await _context.Acreditaciones
                                .Where(a => a.UsuarioId == usuario.Id)
                                .Select(a => new {a.Penalizaciones, a.Cupones})
                                .SingleOrDefaultAsync();
                return Ok(datosUser);

            } catch (Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }

        [HttpDelete("eliminar/{id}")]
        public async Task<IActionResult> EliminarCuenta(int id) {
            try {
                var usuario = await _userManager.FindByIdAsync(id.ToString());

                if (usuario == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                var mensajeEnviar = "Usuario eliminado correctamente";
                if (usuario.Rol == Rol.profe)
                {
                    var clasesCronogramas = await _context.ClaseCronogramas
                        .Where(c => c.UsuarioId == id)
                        .ToListAsync();

                    var clasesReales = await _context.ClaseReales
                        .Where(c => c.UsuarioId == id)
                        .ToListAsync();


                    if (clasesCronogramas.Any() || clasesReales.Any())
                    {
                        return BadRequest(new { mensaje = "No se puede eliminar el profesor, primero no debe tener clases asignadas" });
                    }
                    
                    /*
                    DESCOMENTAR SEGUN QUE DIGA TADEO
                    var clasesCronogramas = await _context.ClaseCronogramas
                        .Where(c => c.UsuarioId == id)
                        .ToListAsync();

                    foreach (var clase in clasesCronogramas)
                    {
                        clase.UsuarioId = null;
                    }
                    var clasesReales = await _context.ClaseReales
                        .Where(c => c.UsuarioId == id)
                        .ToListAsync();

                    foreach (var clase in clasesReales)
                    {
                        clase.UsuarioId = null;
                    }

                    mensajeEnviar = "Profesor eliminado correctamente, sus clases han quedado sin profesor asignado";
                */
                }

                if( usuario.Rol == Rol.usuario || usuario.Rol == Rol.membresia)
                {
                    var ahora = DateTime.Now;
                    var anotadosClase = await _context.Anotados
                        .Where(a => a.UsuarioId == id &&
                                    a.Clase.Fecha > ahora)
                        .Select(a => a.Clase)
                        .ToListAsync();
                    foreach(var clase in anotadosClase)
                    {
                        clase.Inscriptos--;
                    }
                    await _context.Resenias.Where(r => r.UsuarioId == id).ExecuteDeleteAsync();

                    await _context.Membresias.Where(m => m.UsuarioId == id).ExecuteDeleteAsync();

                    await _context.Acreditaciones.Where(a => a.UsuarioId == id).ExecuteDeleteAsync();
                    // no hice nada en refresh tokens
                }

                

                usuario.Eliminado = true;

                await _context.SaveChangesAsync();

                return Ok(new { mensaje = mensajeEnviar });
            
            } catch (Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
        }

        [HttpGet("nombre")]
        public async Task<IActionResult> GetNombre()
        {
            try
            {
                Usuario usuario = await _userManager.GetUserAsync(User);
                
                return usuario == null ? Ok() : Ok(new { nombre = usuario.Nombre , apellido = usuario.Apellido });
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return StatusCode(500, e.Message);
            }
        }
    }
}
