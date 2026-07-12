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
    public async Task<bool> isClienteAnotado(int userId, int claseId)
    {
        Usuario u = await _context.Anotados.Where(a => a.ClaseRealId == claseId && a.UsuarioId == userId && a.EstadoInscripcion == EstadoInscripcion.seniado && a.EstadoInscripcion >= EstadoInscripcion.seniado)
                                            .Select(a => a.Usuario)
                                            .FirstOrDefaultAsync();
        return u != null;
    }
    public List<int> getInscriptos(int idclase)
    {
        List<Anotado> historial = _context.Anotados.Where(c => c.ClaseRealId == idclase && (c.EstadoInscripcion == EstadoInscripcion.completo || c.EstadoInscripcion == EstadoInscripcion.cupon)).ToList();
        List<int> usuarios = new List<int>();
        foreach (Anotado histo in historial)
        {
            usuarios.Add(histo.UsuarioId);
        }
        return usuarios;
    }
    
    public List<int> getSeniados(int idclase)
    {
        List<Anotado> historial = _context.Anotados.Where(c => c.ClaseRealId == idclase && c.EstadoInscripcion == EstadoInscripcion.seniado).ToList();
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
    
}