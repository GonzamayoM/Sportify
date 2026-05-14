public class CrearClase
{
    private readonly SportifyDB _context;

    public CrearClase(SportifyDB context)
    {
        _context = context;
    }

    public void CrearClaseCronograma(ClaseCronograma claseCronograma)
    {
        _context.ClaseCronogramas.Add(claseCronograma);
        _context.SaveChanges();
    }
}