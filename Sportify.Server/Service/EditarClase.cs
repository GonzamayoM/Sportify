public class EditarClase
{
    private readonly SportifyDB _context;

    public EditarClase(SportifyDB context)
    {
        _context = context;
    }

    public void EditarClaseReal(ClaseCronograma claseCronograma)
    {
        var clase = _context.ClaseCronogramas.Find(claseCronograma.Id);
        if (clase != null)
        {
            clase.Cupo = claseCronograma.Cupo;
            clase.Descripcion = claseCronograma.Descripcion;
            clase.NombreActividad = claseCronograma.NombreActividad;
            clase.Precio = claseCronograma.Precio;
            clase.Hora = claseCronograma.Hora;
            clase.Dia = claseCronograma.Dia;
            _context.SaveChanges();
        }
    }
}