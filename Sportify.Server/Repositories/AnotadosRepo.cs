using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Models;
using Sportify.Server.Enums;
namespace Sportify.Server.Repositories;

public class AnotadosRepo
{
    private readonly SportifyDB _context;
    public AnotadosRepo(SportifyDB context)
    {
        this._context = context;
    }

    public async Task<bool> isClientePagadoCompleto(int userId, int claseId)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == claseId && a.UsuarioId == userId && a.EstadoInscripcion >= Enums.EstadoInscripcion.completo);

    }

    public async Task<bool> isClienteAnotadoIndividual(int userId, int claseId)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == claseId && 
                                                    a.UsuarioId == userId && 
                                                    a.EstadoInscripcion == EstadoInscripcion.seniado);
    }
    public async Task<bool> isClienteAnotadoMembresia(int userId, int claseId)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == claseId && 
                                                    a.UsuarioId == userId && 
                                                    a.EstadoInscripcion == EstadoInscripcion.reservado);
    }
    public List<int> getInscriptos(int idclase)
    {
        List<Anotado> historial = _context.Anotados.Where(c => c.ClaseRealId == idclase && (c.EstadoInscripcion == EstadoInscripcion.completo || c.EstadoInscripcion == EstadoInscripcion.cupon || c.EstadoInscripcion == EstadoInscripcion.seniado) && !c.Cancelado).ToList();
        List<int> usuarios = new List<int>();
        foreach (Anotado histo in historial)
        {
            usuarios.Add(histo.UsuarioId);
        }
        return usuarios;
    }
    
    public List<int> getSeniados(int idclase)
    {
        List<Anotado> historial = _context.Anotados.Where(c => c.ClaseRealId == idclase && c.EstadoInscripcion == EstadoInscripcion.seniado && !c.Cancelado).ToList();
        List<int> usuarios = new List<int>();
        foreach (Anotado histo in historial)
        {
            usuarios.Add(histo.UsuarioId);
        }
        return usuarios;
    }
    public List<int> getSeniados2(int idclase)
    {
        List<Anotado> historial = _context.Anotados.Where(c => c.ClaseRealId == idclase  && !c.Cancelado).ToList();
        List<int> usuarios = new List<int>();
        foreach (Anotado histo in historial)
        {
            usuarios.Add(histo.UsuarioId);
        }
        return usuarios;
    }
    
    public void cancelarTurno(int id, int idclase)
    {
        Anotado user = _context.Anotados.FirstOrDefault(u => u.UsuarioId == id && u.ClaseRealId == idclase && !u.Cancelado);
        if (user != null)
        {
            user.Cancelado = true;
            _context.SaveChanges();
        }
    }
    public Boolean verificarMembresia(int id, int cronoid)
    {
        Membresia membresia= _context.Membresias.FirstOrDefault(m => m.UsuarioId == id && m.ClaseCronogramaId == cronoid && m.Vencimiento > DateTime.Now);
        if (membresia != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<Membresia> crearMembresia(int userId, int idCrono, DateTime fechaClaseInicial)
    {
        DateTime finDeMes = new DateTime(fechaClaseInicial.Year, 
                                         fechaClaseInicial.Month, 
                                         DateTime.DaysInMonth(fechaClaseInicial.Year, fechaClaseInicial.Month));

        Membresia mem = _context.Membresias.Add(new Membresia
        {
            UsuarioId = userId,
            ClaseCronogramaId = idCrono,
            Vencimiento = finDeMes.AddDays(1),
            FechaInicio = DateTime.Today 
        }).Entity;

        await _context.SaveChangesAsync();

        return mem;
    }

    public List<int> getClasesRealesSinReservar(List<int> clasesReales)
{
    return clasesReales
        .Where(id => !_context.Anotados.Any(a => a.ClaseRealId == id))
        .ToList();
}

    public async Task<Membresia> renovarMembresia(int userId, int cronoId)
    {
        Membresia m = _context.Membresias.FirstOrDefault(m=>m.ClaseCronogramaId == cronoId &&
                                                            m.UsuarioId == userId);
        m.Vencimiento = m.Vencimiento.AddMonths(1);
        _context.SaveChanges();
        return m;
    }

    public async Task<DateTime> getVencimientoMembresia(int userId, int cronoId)
    {
        return await _context.Membresias.Where(m=>m.ClaseCronogramaId == cronoId && m.UsuarioId == userId)
                                    .Select(m=>m.Vencimiento).FirstOrDefaultAsync();
    }

    public async Task marcarClasesComoCompletas(int[] idClasesReales, int userId)
    {
        var clases = await _context.Anotados
            .Where(a => idClasesReales.Contains(a.ClaseRealId) && 
                                               (a.EstadoInscripcion == EstadoInscripcion.comprando || a.EstadoInscripcion == EstadoInscripcion.reservado)  && 
                                               a.UsuarioId == userId && 
                                               a.Cancelado == false)
            .ToListAsync();

        foreach(var c in clases)
            c.EstadoInscripcion = EstadoInscripcion.completo;

        await _context.SaveChangesAsync();
    }

    public async Task CreateAllNoAsistido(int idClaseReal)
    {
        await _context.Anotados.Where(a =>
                a.ClaseRealId == idClaseReal &&
                a.EstadoInscripcion >= EstadoInscripcion.completo &&
                !a.Cancelado &&
                !_context.ClaseHistorial.Any(h=> h.ClaseRealId == idClaseReal && h.UsuarioId == a.UsuarioId))
            .ForEachAsync(a => _context.ClaseHistorial.AddAsync(
                new ClaseHistorial
                {
                    Asistio = false,
                    ClaseRealId = idClaseReal,
                    UsuarioId = a.UsuarioId ,
                }));
    }
}