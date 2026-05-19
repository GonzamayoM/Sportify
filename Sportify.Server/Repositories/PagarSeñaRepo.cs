using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Models;


namespace Sportify.Server.Repositories;

public class PagarSeñaRepo
{
    private readonly SportifyDB _context;

    public PagarSeñaRepo(SportifyDB context)
    {
        _context = context;
    }

    // al pagarse el resto de una o varias clases, se deben marcar todas como pagadas en historialClase
    public async Task<int> SetClasesSeñadas(List<int> clasesRealIds)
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

    public async Task<int> onPagoSeñaFail(List<int> clasesRealIds, int userId)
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
}