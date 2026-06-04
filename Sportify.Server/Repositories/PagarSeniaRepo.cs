using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Sportify.Server.Context;
using Sportify.Server.Models;


namespace Sportify.Server.Repositories;

public class PagarSeniaRepo
{
    private readonly SportifyDB _context;

    public PagarSeniaRepo(SportifyDB context)
    {
        _context = context;
    }

    // al pagarse el resto de una o varias clases, se deben marcar todas como pagadas en historialClase
    public async Task<int> SetClasesSeniadas(List<int> clasesRealIds)
    {
        if (clasesRealIds.Count == 0)
        {
            return 0;
        }

        var clases = await _context.Anotados
            .Where(a => clasesRealIds.Contains(a.ClaseRealId) && a.Seniado == false)
            .ToListAsync();

        foreach(var c in clases)
            c.Seniado = true;

        return await _context.SaveChangesAsync();
    }

    public async Task SetClaseSeniada(int idClaseReal, int idUsuario)
    {
        await this._context.Anotados
            .Where(a => a.UsuarioId == idUsuario && a.ClaseRealId == idClaseReal && !a.Cancelado && !a.Seniado)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Seniado, true));
    }

    public async Task<int> onPagoSeniaFail(List<int> clasesRealIds, int userId)
    {
        if (clasesRealIds.Count == 0)
        {
            return 0;
        }
        await _context.Anotados
            .Where(a => clasesRealIds.Contains(a.ClaseRealId) && a.UsuarioId == userId && !a.Seniado)
            .ExecuteDeleteAsync();

        var clases = await _context.ClaseReales
            .Where(c => clasesRealIds.Contains(c.Id))
            .ToListAsync();
        
        foreach(var c in clases){
            c.Inscriptos -= 1;
        }

        return await _context.SaveChangesAsync();
    }

    public async Task<bool> HasUsuarioCupon(int idUsuario)
    {
        return await _context.Acreditaciones.AnyAsync(a => a.UsuarioId == idUsuario && a.Cupones > 0);
    }

    public async Task RemoveCupon(int idUsuario)
    {
        _context.Acreditaciones.Where(a => a.UsuarioId == idUsuario && a.Cupones > 0).ExecuteUpdateAsync(s => s
            .SetProperty(a => a.Cupones, a => a.Cupones- 1));
    }
}