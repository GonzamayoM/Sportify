using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class ClaseHistorial{

    public int Id { get; set; }
    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public int ClaseRealId { get; set; }
    
    [ForeignKey(nameof(ClaseRealId))]
    public ClaseReal? Clase { get; set; }
    
    public bool Asistio { get; set; }
    public bool Pagada { get; set; }

}