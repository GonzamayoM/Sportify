using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class Acreditacion{

    public int Id { get; set; }
    public int UsuarioId { get; set; }
    
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
    
    public int Cupones { get; set; }
    public int Penalizaciones { get; set; }
    public bool Recargo { get; set; }

}