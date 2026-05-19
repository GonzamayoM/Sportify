using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Enums;
namespace Sportify.Server.Repositories;
public class ClaseHistorialRepo
{
    private readonly SportifyDB _context;

    public ClaseHistorialRepo(SportifyDB context)
    {
        _context =context;
    }
    /*public List<int> getInscriptos(int idclase)
    {
        List<ClaseHistorial> historial= _context.ClaseHistorial.Where( c => c.ClaseRealId == idclase ).ToList();
        List<int> usuarios= new List<int>();
        foreach(ClaseHistorial histo in historial)
        {
            usuarios.Add(histo.UsuarioId);
        }
        return usuarios;
    }*/

}