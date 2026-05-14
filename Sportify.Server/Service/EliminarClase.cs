public class EliminarClase
{
    private readonly SportifyDB _context;

    public EliminarClase(SportifyDB context)
    {
        _context = context;
    }

    public void EliminarClaseReal(int id)
    {
        var clase = _context.ClaseCronogramas.Find(id);
        if (clase != null)
        {
            clase.Eliminado = true;
            _context.SaveChanges();
        }
    }
}