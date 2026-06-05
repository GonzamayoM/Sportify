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

    public async Task<List<ClaseReal>> GetClases(List<int> clasesRealIds)
    {
        return _context.ClaseReales
            .Where(c => clasesRealIds.Contains(c.Id))
            .ToList();
    }

    public double GetPrecioClases(int[] clasesRealIds)
    {
        var claseRealIdsList = clasesRealIds.ToList();

        if (claseRealIdsList.Count == 0)
        {
            return 0;
        }

        var clases = _context.ClaseReales
            .Where(c => claseRealIdsList.Contains(c.Id))
            .ToList();
        // Console.WriteLine("Cantida de clases recuperadas: " + clases.Count);
        if (clases.Count > 0)
            // el ! implica que c no es null, no se si esto sea cierto
            return clases.Sum(c => c!.Precio);
        else
            return 0;
    }
    public async Task<bool> GetRecargo(int userId)
    {
        // busco si el usuario tiene 3 o mas penalizaciones, en tal caso indico que tiene penalizaciones
        return await _context.Acreditaciones.AnyAsync(a => a.UsuarioId == userId && a.Penalizaciones >= 3);
    }
    // cuando pagar seña retornta success, se debe marcar el recargo como true y eliminar las 3 penalizaciones
    public async Task marcarRecargo(int userId)
    {
        var anotado = _context.Anotados.FirstOrDefault(a => a.UsuarioId == userId);
        anotado.Recargo = true;
        _context.SaveChanges();
    }
    // cuando pagar seña retornta success, se debe marcar el recargo como true y eliminar las 3 penalizaciones
    public async Task reducirPenalizaciones(int userId)
    {
        var acreditado = _context.Acreditaciones.FirstOrDefault(a => a.UsuarioId == userId);
        acreditado.Penalizaciones -= 3;
        _context.SaveChanges();
    }

    // al pagarse el resto de una o varias clases, se deben marcar todas como pagadas en historialClase
    public async Task<int> SetClasesSeniadas(List<int> clasesRealIds, int userId)
    {
        if (clasesRealIds.Count == 0)
        {
            return 0;
        }

        var clases = await _context.Anotados
            .Where(a => clasesRealIds.Contains(a.ClaseRealId) && 
                                               a.Seniado == false && 
                                               a.UsuarioId == userId && 
                                               a.Cancelado == false)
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
    
    // usado para ver si el usuario ya pago antes de hacer el onFail
    // retorna true si al menos una de las clases pasadas ya esta pagada
    public async Task<bool> isAlreadyPayed(List<int> clasesRealIds, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => clasesRealIds.Contains(a.ClaseRealId) &&
                                                     a.UsuarioId == idUsuario && 
                                                     a.Seniado == true);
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
            if (c.Inscriptos > 0) c.Inscriptos -= 1;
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