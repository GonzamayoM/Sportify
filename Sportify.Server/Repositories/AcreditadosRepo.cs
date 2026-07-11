using Sportify.Server.Context;
using Sportify.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Sportify.Server.Repositories;

public class AcreditadosRepo
{
    private readonly SportifyDB _context;

    public AcreditadosRepo(SportifyDB context)
    {
        _context = context;
    }

    public void agregarAcreditado(Acreditacion acreditacion)
    {
        _context.Acreditaciones.Add(acreditacion); // Recibo la acreditacion y la agrego a la base de datos.
        _context.SaveChanges();
    }
    
    public async Task<bool> HasUsuarioCupon(int idUsuario)
    {
        return await _context.Acreditaciones.AnyAsync(a => a.UsuarioId == idUsuario && a.Cupones > 0);
    }

    public async Task RemoveCupon(int idUsuario)
    {
        await _context.Acreditaciones.Where(a => a.UsuarioId == idUsuario && a.Cupones > 0).ExecuteUpdateAsync(s => s
            .SetProperty(a => a.Cupones, a => a.Cupones- 1));
    }

    public async Task AddCupon(int idUsuario)
    {
        await _context.Acreditaciones.Where(a=> a.UsuarioId == idUsuario).ExecuteUpdateAsync(s => s
            .SetProperty(a => a.Cupones, a2 => a2.Cupones + 1));
    }

    public async Task AddPenalizacion(int idUsuario)
    {
        await _context.Acreditaciones.Where(a=> a.UsuarioId == idUsuario).ExecuteUpdateAsync(s => s
            .SetProperty(a => a.Penalizaciones, a2 => a2.Penalizaciones + 1));
    }

    // No es asincrono pq es utilizado por cancelar turno dentro de una transaccion
    public async Task<bool> HaveMembresiaVigente(int idUsuario, int idClaseCronograma)
    {
        return await _context.Membresias.AnyAsync(m=> m.UsuarioId == idUsuario && m.ClaseCronogramaId == idClaseCronograma && m.Vencimiento > DateTime.Now);
    }

    public async Task<bool> HasPenalizacion(int userId)
    {
        return await _context.Acreditaciones.AnyAsync(a=>a.UsuarioId == userId && a.Penalizaciones >= 3);
    }
}