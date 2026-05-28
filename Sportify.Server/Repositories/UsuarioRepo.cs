using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Enums;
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
      /* if (!_context.Usuarios.Any(u => u.Rol == Rol.profe))
        {
            agregar();
        }*/
       
       return _context.Usuarios.Where(u => !u.Eliminado && u.Rol == Rol.profe ).ToList();
    }
    /*private void agregar(){
        Usuario usuario = new Usuario("Gonzalo","gonzalo@example.com","password123",Rol.profe,Genero.masculino);
       Usuario usuario1 = new Usuario("julio","gonzalo1@example.com","password123",Rol.profe,Genero.masculino);
       Usuario usuario2 = new Usuario("Emilio","jaureguilordaemilio@gmail.com","password123",Rol.profe,Genero.masculino);
         _context.Usuarios.Add(usuario);
         _context.Usuarios.Add(usuario1);
         _context.Usuarios.Add(usuario2);
         _context.SaveChanges();

    }*/
    
    public Usuario getUsuario(int id)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Id == id && !u.Eliminado);
    }
}