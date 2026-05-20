using System;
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
    public List<ClaseHistorial> GetClasesAPagar(int userId)
    {
        var deudas = _context.ClaseHistorial
            .Include(ch => ch.Clase)
            .Where(ch => ch.UsuarioId == userId && !ch.Pagada)
            .ToList();

        return deudas;
    }

    public double GetPrecioClases(List<int> clasesHistorialIds)
    {
        var clases = _context.ClaseHistorial
            .Where(ch => clasesHistorialIds.Contains(ch.Id))
            .Select(ch => ch.Clase)
            .ToList();

        if (clases.Count > 0)
            // el ! implica que c no es null, no se si esto sea cierto
            return clases.Sum(c => c!.Precio);
        else
            return 0;
    }
    // al pagarse el resto de una o varias clases, se deben marcar todas como pagadas en historialClase
    public async Task<int> SetClasesPagadas(List<int> clasesHistorialIds)
    {
        var clases = await _context.ClaseHistorial
            .Where(ch => clasesHistorialIds.Contains(ch.Id) && ch.Pagada == false)
            .ToListAsync();

        foreach(var c in clases)
            c.Pagada = true;

        return await _context.SaveChangesAsync();
    }
}
