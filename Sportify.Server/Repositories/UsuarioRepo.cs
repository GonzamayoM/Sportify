using Sportify.Server.Context;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using System.Security.Claims;

namespace Sportify.Server.Repositories;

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

        return _context.Usuarios.Where(u => !u.Eliminado && u.Rol == Rol.profe).ToList();
    }

    public Usuario getUsuario(int id)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Id == id && !u.Eliminado);
    }
    public void agregarCupones(int id)
    {
        Acreditacion user = _context.Acreditaciones.FirstOrDefault(u => u.UsuarioId == id);
        user.Cupones++;
        _context.SaveChanges();
    }
    
     public int GetCurrentUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (idClaim == null)
            throw new UnauthorizedAccessException("No se pudo identificar al usuario.");

        return int.Parse(idClaim);
    }
}