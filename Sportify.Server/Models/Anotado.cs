using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class Anotado{

    public int Id { get; set; }
    public bool Confirmado { get; set; }
    public bool Seniado { get; set; }
    public bool Recargo { get; set; }
    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public int ClaseRealId { get; set; }
    
    [ForeignKey(nameof(ClaseRealId))]
    public ClaseReal? Clase { get; set; }
    
    public int? Posicion { get; set; }
    
    public Boolean Cancelado { get; set; }
}