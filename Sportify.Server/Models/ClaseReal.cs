using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class ClaseReal{

    public int Id { get; set; }
    public int Cupo { get; set; }
    
    public int Inscriptos { get; set; }
    
    public bool Cancelado { get; set; }
    public string Descripcion { get; set; } = "";
    public string NombreActividad { get; set; } = "";
    public int UsuarioId { get; set; }
    
    // Apunta siempre a la posicion que tiene que confirmar o salir de la lista. Es decir cuando ya hay un lugar libre es cuando
    public int SigListaPos { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public int ClaseCronogramaId { get; set; }
    
    [ForeignKey(nameof(ClaseCronogramaId))]
    public ClaseCronograma? ClaseCronograma { get; set; }
    
    public double Precio { get; set; }
    public DateTime Fecha { get; set; }

}