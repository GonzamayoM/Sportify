using Sportify.Server.Context;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using System.Security.Claims;
using Sportify.Server.Controllers.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Sportify.Server.Repositories;

public class UsuariosXClaseRepo
{
    private readonly SportifyDB _context;
 
    public UsuariosXClaseRepo(SportifyDB context)
    {
        _context = context;
    }

    /*
    public List<UsuariosXClaseDto> GetUsuariosXClase(int claseRealId)
    {
         var anotados = _context.Anotados
            .Include(a => a.Usuario)
            .Where(a => a.ClaseRealId == claseRealId)
            .ToList();

        var historiales = _context.ClaseHistorial
                .Where(h => h.ClaseRealId == claseRealId)
                .ToList();
        
        return anotados.Select(a =>
        {
            var historial = historiales.FirstOrDefault(h => h.UsuarioId == a.UsuarioId);

            return new UsuariosXClaseDto
            {
                UsuarioId = a.UsuarioId,
                Nombre = a.Usuario?.Nombre,
                Apellido = a.Usuario?.Apellido,
                Asistio = historial?.Asistio ?? false,
            };
        }).ToList();
    }*/
    
    public List<UsuariosXClaseDto> GetUsuariosXClase(int claseRealId)
    {
        return _context.ClaseHistorial
            .Where(h => h.ClaseRealId == claseRealId)
            .Select(h=> new UsuariosXClaseDto
            {
                UsuarioId = h.UsuarioId,
                Nombre = h.Usuario.Nombre,
                Apellido = h.Usuario.Apellido,
                Asistio = h.Asistio,
            })
            .ToList();
    }
}