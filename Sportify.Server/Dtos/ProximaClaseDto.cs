namespace Sportify.Server.Dtos;

public record ProximaClaseDto(
    String NombreActividad,
    String dia,
    String hora,
    bool seniado,
    int? Posicion,
    int IdAnotado,
    bool siguiente,
    int IdClaseReal,
    double precio
);