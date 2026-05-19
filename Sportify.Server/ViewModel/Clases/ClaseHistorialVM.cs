namespace Sportify.Server.ViewModel.Clases;

public class ClaseHistorialVM {
    public int Id { get; set; } //deberia ser clase real id?

    public string NombreActividad { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public string Estado { get; set; }

    public DateTime Fecha { get; set; }

    public TimeOnly Hora {get; set;}

    public bool Cancelado { get; set; }

    public bool Asistio { get; set; }

    public bool Pagada { get; set; }

    public double Precio { get; set; }
}