using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class Resenia
{

    public int Id { get; set; }
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public string Nombre { get; set; } = "";
    public string Comentario { get; set; } = "";
    public double Puntaje { get; set; }

    public int IdClaseCronograma { get; set; }
}