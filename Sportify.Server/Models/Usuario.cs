using Sportify.Server.Enums;
using Microsoft.AspNetCore.Http;

namespace Sportify.Server.Models;

public class Usuario {

    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public IFormFIle Planilla { get; set; } = "";
    public string Token { get; set; } = "";
    public string Contrasenia { get; set; } = "";
    //public string ContraseniaHash { get; set; } = "";
    public bool Eliminado { get; set; }
    
    public DateTime Nacimiento { get; set; }

    public Rol Rol { get; set; }
    public Genero Genero { get; set; }

}

