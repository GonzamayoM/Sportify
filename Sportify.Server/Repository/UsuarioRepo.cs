using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
public class UsuarioRepo
{
    private readonly SportifyDB _context;

    public UsuarioRepo(SportifyDB context)
    {
        _context = context;
    }

    public List<Usuario> GetUsuarios()
    {
        return _context.Usuarios.where(u => !u.Eliminado && u.Rol == Rol.profe ).ToList();
    }
}