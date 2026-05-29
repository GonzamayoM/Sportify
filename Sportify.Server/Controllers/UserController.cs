using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Services;
using Sportify.Server.ViewModel;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
using Sportify.Server.ViewModel.User;
using Sportify.Server.ViewModel.Clases;
using Sportify.Server.Enums;
using System.Security.Claims;
using Sportify.Server.Context;
using Microsoft.EntityFrameworkCore;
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
                //var usuario = await _userManager.GetUserAsync(User);
                int usuarioId = 2; // HARDCODEADO SOLO PARA TEST

                var usuario = await _context.Usuarios.FindAsync(usuarioId);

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
                //var usuario = await _userManager.GetUserAsync(User);

                int usuarioId = 2; // HARDCODEADO SOLO PARA TEST

                var usuario = await _context.Usuarios.FindAsync(usuarioId);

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
                //var usuario = await _userManager.GetUserAsync(User);

                int usuarioId = 2; // HARDCODEADO SOLO PARA TEST

                var usuario = await _context.Usuarios.FindAsync(usuarioId);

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
                //var usuario = await _userManager.GetUserAsync(User);
                
                int usuarioId = 2; // HARDCODEADO SOLO PARA TEST

                var usuario = await _context.Usuarios.FindAsync(usuarioId);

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
                            a.Clase != null &&
                            !a.Clase.Cancelado &&
                            a.Clase.Fecha > DateTime.Now)
                        .OrderByDescending(h => h.Clase!.Fecha)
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
                        .OrderByDescending(h => h.Clase!.Fecha)
                        .Select(h => new ClaseHistorialVM
                        {
                            Id = h.Id,
                            NombreActividad = h.Clase.NombreActividad,
                            Estado = "finalizada",
                            Descripcion = h.Clase.Descripcion,
                            Fecha = h.Clase.Fecha,
                            Hora = h.Clase.ClaseCronograma.Hora,
                            Precio = h.Clase.Precio,
                            Asistio = h.Asistio,
                            Pagada = h.Pagada
                        })
                        .ToListAsync();
                        return Ok(clasesUser);

                    case EstadoHistorial.Todas:
                        var proximas = await _context.Anotados
                        .Include(a => a.Clase)
                            .ThenInclude(c => c.ClaseCronograma)
                        .Where(a =>
                            a.UsuarioId == usuario.Id &&
                            a.Clase != null &&
                            !a.Clase.Cancelado &&
                            a.Clase.Fecha > DateTime.Now)
                        .OrderByDescending(h => h.Clase!.Fecha)
                        .Select(h => new ClaseHistorialVM
                        {
                            Id = h.Clase.Id,
                            NombreActividad = h.Clase.NombreActividad,
                            Estado = "programada",
                            Descripcion = h.Clase.Descripcion,
                            Fecha = h.Clase.Fecha,
                            Hora = h.Clase.ClaseCronograma.Hora,
                            Precio = h.Clase.Precio
                        })
                        .ToListAsync();

                        var finalizadas = await _context.ClaseHistorial
                        .Include(h => h.Clase)
                            .ThenInclude(c => c.ClaseCronograma)
                        .Where(h => 
                            h.UsuarioId == usuario.Id &&
                            h.Clase != null &&
                            !h.Clase.Cancelado &&
                            h.Clase.Fecha <= DateTime.Now)
                        .OrderByDescending(h => h.Clase!.Fecha)
                        .Select(h => new ClaseHistorialVM
                        {
                            Id = h.Clase.Id,
                            NombreActividad = h.Clase.NombreActividad,
                            Estado = "finalizada",
                            Descripcion = h.Clase.Descripcion,
                            Fecha = h.Clase.Fecha,
                            Hora = h.Clase.ClaseCronograma.Hora,
                            Precio = h.Clase.Precio,
                            Asistio = h.Asistio,
                            Pagada = h.Pagada
                        })
                        .ToListAsync();

                        var todas = finalizadas
                        .Concat(proximas)
                        .OrderByDescending(c => c.Fecha)
                        .ToList();

                        return Ok(todas);

                    default:
                        return BadRequest(new { mensaje = "Filtro inválido" });
                }
            } catch (Exception e) {
                return StatusCode(500, new { mensaje = e.Message });
            }
            
        }

        [HttpPost("crear-prueba")]
        public async Task<IActionResult> CrearPrueba()
        {
            var cronograma = new ClaseCronograma
            {
                Cupo = 20,
                Descripcion = "Clase cronograma de prueba 3",
                NombreActividad = "Pilates",
                Eliminado = false,
                Precio = 2500,
                Hora = new TimeOnly(17, 0),
                Dia = Dia.martes
            };

            _context.ClaseCronogramas.Add(cronograma);
            await _context.SaveChangesAsync();

            var clase = new ClaseReal
            {
                Cupo = 15,
                Cancelado = false,
                Descripcion = "Clase real de prueba 3",
                NombreActividad = "Yoga",
                UsuarioId = 2,
                ClaseCronogramaId = cronograma.Id,
                Precio = 2500,
                Fecha = DateTime.Now.AddDays(3)
            };

            _context.ClaseReales.Add(clase);
            await _context.SaveChangesAsync();

            var historial = new Anotado
            {
                UsuarioId = 2,
                ClaseRealId = clase.Id,
                Confirmado = false,
                Posicion = 4
            };

            _context.Anotados.Add(historial);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Datos de prueba creados correctamente",
                cronogramaId = cronograma.Id,
                claseId = clase.Id,
                historialId = historial.Id
            });
        }
    }
}
