namespace Sportify.Server.Controllers.DTOs;

// Lo que manda el frontend
public class CrearReseniaDto
{
    public int IdClaseCronograma { get; set; }
    public string Comentario { get; set; } = "";
    public double Puntaje { get; set; }
}