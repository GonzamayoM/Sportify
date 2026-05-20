using System.ComponentModel.DataAnnotations.Schema;
using Sportify.Server.Enums;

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

}