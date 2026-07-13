namespace Sportify.Server.Dtos;

public record ProximaClaseDto(
    String NombreActividad,
    String Dia,
    String Hora,
    bool Seniado,
    int? Posicion,
    int IdAnotado,
    bool Siguiente,
    int IdClaseReal,
    double Precio,
    bool OffCancelar
);