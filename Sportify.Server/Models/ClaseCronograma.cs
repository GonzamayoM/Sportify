using System.ComponentModel.DataAnnotations.Schema;
using Sportify.Server.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;
public class ClaseCronograma{

    public int Id { get; set; }
    public int Cupo { get; set; }
    public string Descripcion { get; set; } = "";
    public string NombreActividad { get; set; } = "";
    public bool Eliminado { get; set; }
    public double Precio { get; set; }
    
    public int UsuarioId {get;set;}
    [ForeignKey(nameof(Usuario))]
    public Usuario? usuario; 

    public TimeOnly Hora { get; set; }
    
    public Dia Dia { get; set; }
    
    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public ClaseCronograma(int cupo, string descripcion, string nombreActividad, double precio, TimeOnly hora, Dia dia, int usuarioId)
    {
        Cupo = cupo;
        Descripcion = descripcion;
        NombreActividad = nombreActividad;
        Precio = precio;
        Hora = hora;
        Dia = dia;
        UsuarioId = usuarioId;
    }
    public ClaseCronograma(int cupo, string descripcion, string nombreActividad, double precio, TimeOnly hora, Dia dia)
    {
        Cupo = cupo;
        Descripcion = descripcion;
        NombreActividad = nombreActividad;
        Precio = precio;
        Hora = hora;
        Dia = dia;
    }
    public ClaseCronograma() { }
    
        
    }
