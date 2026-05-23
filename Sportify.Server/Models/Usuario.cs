using Sportify.Server.Enums;

namespace Sportify.Server.Models;

public class Usuario {

    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Planilla { get; set; } = "";
    public string Token { get; set; } = "";
    public string Contrasenia { get; set; } = "";
    public bool Eliminado { get; set; }
    
    public DateTime Nacimiento { get; set; }

    public Rol Rol { get; set; }
    public Genero Genero { get; set; }
    public Usuario(string nombre, string email, string contrasenia, Rol rol, Genero genero)
    {
        Nombre = nombre;
        Apellido= "hola";
        Email = email;
        Contrasenia = contrasenia;
        Rol = rol;
        Genero = genero;
    }
}

