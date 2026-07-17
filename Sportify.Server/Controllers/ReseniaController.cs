using Sportify.Server.Repositories;
using Sportify.Server.Models;
using Sportify.Server.Controllers.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text;
using Sportify.Server.Enums;
using Sportify.Server.Context;
using Sportify.Server.ViewModel.Authentication;
using Sportify.Server.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Dtos;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("/[controller]")]
public class ReseniaController : ControllerBase
{
    // Tools que va a usar el controller acá: 
    private readonly ClaseRepo _claseRepo;
    private readonly UsuarioRepo _usuarioRepo;
    private readonly SportifyDB _context;

    public ReseniaController(ClaseRepo claseRepo, UsuarioRepo usuarioRepo, SportifyDB context)
    {
        _claseRepo = claseRepo;
        _usuarioRepo = usuarioRepo;
        _context = context;
    }

    [HttpPost("resenia")]
    public async Task<IActionResult> CrearResenia([FromBody] CrearReseniaDto dto)
    {
        // Validar que el puntaje esté entre 0 y 5
        if (dto.Puntaje < 0 || dto.Puntaje > 5)
        {
            return BadRequest("El puntaje debe estar ebtre 0 y 5;");
        }

        // Traerme el usuario actual.
        var userId = _usuarioRepo.GetCurrentUserId(HttpContext.User);

        // Chuequear que no haya reseñado la clase anteriormente.
        var yaResenio = await _context.Resenias.AnyAsync(r => r.UsuarioId == userId && r.IdClaseCronograma == dto.IdClaseCronograma);
        if (yaResenio)
        {
            return BadRequest("Ya reseñaste esta clase anteriormente.");
        }

        var userId2 = _usuarioRepo.GetCurrentUserId(HttpContext.User);
    
        List<int> idsClases = this.ObtenerClasesReales(dto.IdClaseCronograma);
        // Chequear que haya asistido a la clase.

        var asistio = await _context.ClaseHistorial
            .AnyAsync(ch => ch.UsuarioId == userId 
                  && idsClases.Contains(ch.ClaseRealId) 
                  && ch.Asistio);  

        if (!asistio)
        {
            return BadRequest("No puedes reseñar una clase a la que no asististe.");
        }

        // Chequeo que el usuario no sea un profesor.
        var usuario = await _context.Usuarios.FindAsync(userId);
        if (usuario.Rol == Rol.profe)
        {
            return BadRequest("Los profesores no pueden reseñar clases.");
        }

        // Agregar la reseña
        var resenia = new Resenia
        {
            UsuarioId = userId,
            IdClaseCronograma = dto.IdClaseCronograma,
            Comentario = dto.Comentario,
            Puntaje = dto.Puntaje,
            Fecha = DateTime.Now
        };

        _context.Resenias.Add(resenia);
        await _context.SaveChangesAsync();

        return Ok();
    }

    public List<int> ObtenerClasesReales(int idcrono)
    {  
        List<ClaseReal> clases= _context.ClaseReales.Where( c => c.ClaseCronogramaId == idcrono && c.Cancelado == false).ToList();
        List<int> ids =new List<int>();
        foreach( ClaseReal clase in clases)
        {
            ids.Add(clase.Id);
        }
        return ids;
    }
    // Para listar las reseñas ya existentes de esa clase
    [HttpGet("clase-cronograma/{idClaseCronograma}")]
    public async Task<IActionResult> ListarPorClase(int idClaseCronograma)
    {
        var resenias = await _context.Resenias
            .Where(r => r.IdClaseCronograma == idClaseCronograma)
            .Include(r => r.Usuario)
            .Select(r => new ReseniaResponseDto
            {
                Id = r.Id,
                NombreUsuario = r.Usuario.Nombre,
                ApellidoUsuario = r.Usuario.Apellido,
                Comentario = r.Comentario,
                Puntaje = r.Puntaje,
                Fecha = r.Fecha
            })
            .ToListAsync();

        return Ok(resenias);
    }
}