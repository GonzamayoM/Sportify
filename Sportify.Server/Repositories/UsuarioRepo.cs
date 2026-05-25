using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Enums;
namespace Sportify.Server.Repository;
public class UsuarioRepo
{
    private readonly SportifyDB _context;

    public UsuarioRepo(SportifyDB context)
    {
        _context = context;
    }

    public List<Usuario> GetProfesores()
    {
       /*if (!_context.Usuarios.Any(u => u.Rol == Rol.profe))
        {
            agregar();
        }*/
       
       return _context.Usuarios.Where(u => !u.Eliminado && u.Rol == Rol.profe ).ToList();
    }
    
    public Usuario getUsuario(int id)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Id == id && !u.Eliminado);
    }
}