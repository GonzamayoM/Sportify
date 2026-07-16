using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class Membresia{

    public int Id { get; set; }

    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public int ClaseCronogramaId { get; set; }
    
    [ForeignKey(nameof(ClaseCronogramaId))]
    public ClaseCronograma? ClaseCronograma { get; set; }
    
    public DateTime Vencimiento { get; set; }
    public DateTime FechaInicio { get; set; }

    public DateTime FechaInicio { get; set; }

}