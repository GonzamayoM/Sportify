namespace Sportify.Server.Dtos;
public record ClaseCronogramaDTO(int Id, bool Full, bool Today, String dia, String hora, String NombreActividad, String Descripcion);