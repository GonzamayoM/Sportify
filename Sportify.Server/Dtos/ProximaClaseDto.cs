namespace Sportify.Server.Dtos;

public record ProximaClaseDto(
    String NombreActividad,
    String dia,
    String hora,
    int? Posicion,
    int IdAnotado
);