using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class ClaseReal{

    public int Id { get; set; }
    public int Cupo { get; set; }
    
    [ConcurrencyCheck]
    public int Inscriptos { get; set; }
    
    public bool Cancelado { get; set; }
    public string Descripcion { get; set; } = "";
    public string NombreActividad { get; set; } = "";
    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public int ClaseCronogramaId { get; set; }
    
    [ForeignKey(nameof(ClaseCronogramaId))]
    public ClaseCronograma? ClaseCronograma { get; set; }
    
    public double Precio { get; set; }
    public DateTime Fecha { get; set; }

}