

//IMPORTAR ACTIVIDAD


namespace Sportify.Server.ViewModel.Stats
{
    public class StatsAsistenciaVM
    {
        public string Actividad { get; set; }

        public int CantidadClases { get; set; }

        public int Reservas { get; set; }

        public int Asistencias { get; set; }

        public int Cancelaciones { get; set; }

        public double PorcentajeAsistencia { get; set; }

        public double PorcentajeCancelacion { get; set; }
    }
    
}