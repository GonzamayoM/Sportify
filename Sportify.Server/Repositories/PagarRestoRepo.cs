using System;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Models;

namespace Sportify.Server.Repositories;

public class PagarRestoRepo
{
    private readonly SportifyDB _context;

    public PagarRestoRepo(SportifyDB context)
    {
        _context = context;
    }

    // devolvera una lista con todas las clases que no se terminaron de pagar
    // con el fin de saber sus datos  
    public List<ClaseReal?> GetClasesAPagar(int userId)
    {
        var deudas = _context.ClaseHistorial
            .Include(ch => ch.Clase)
            .Where(ch => ch.UsuarioId == userId && !ch.Pagada && ch.Clase != null && !ch.Clase.Cancelado)
            .Select(ch => ch.Clase)
            .ToList();

        return deudas;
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
        Console.WriteLine("Cantida de clases recuperadas: " + clases.Count);
        if (clases.Count > 0)
            // el ! implica que c no es null, no se si esto sea cierto
            return clases.Sum(c => c!.Precio);
        else
            return 0;
    }
    // al pagarse el resto de una o varias clases, se deben marcar todas como pagadas en historialClase
    public async Task<int> SetClasesPagadas(List<int> clasesRealIds, int userId)
    {
        if (clasesRealIds.Count == 0)
        {
            return 0;
        }

        var clases = await _context.ClaseHistorial
            .Where(ch => clasesRealIds.Contains(ch.ClaseRealId) && ch.Pagada == false && ch.UsuarioId == userId)
            .ToListAsync();

        foreach(var c in clases)
            c.Pagada = true;

        return await _context.SaveChangesAsync();
    }

    public bool GetRecargo(int userId, int claseId)
    {
        Console.WriteLine("LLEGUE PORFAVOE");
        // ¿HAY UNA SOLA ACREDITACION POR USER (uso singleOrDefault porque supongo que si))?
        var recargo = _context.Anotados.Any(a => a.ClaseRealId == claseId && a.UsuarioId == userId && a.Recargo);

        Console.WriteLine("LLEGUE PORFAVOEe2e2ee2e2e2");
        return recargo;
    }
}
