namespace Sportify.Server.Controllers.DTOs;

// Lo que manda el backend al frontend
public class ReseniaResponseDto
{
    public int Id { get; set; } // Id de la reseña
    public string NombreUsuario { get; set; } = "";
    public string ApellidoUsuario { get; set; } = "";
    public string Comentario { get; set; } = "";
    public double Puntaje { get; set; }
    public DateTime Fecha { get; set; }
}