public class ClaseController
{

    public void CrearClase(ClaseCronograma claseCronograma)
    {
     CrearClase crearClase = new CrearClase(new SportifyDB());
    crearClase.CrearClaseCronograma(claseCronograma);
    }
    public void EliminarClase(int id)
    {
        EliminarClase eliminarClase = new EliminarClase(new SportifyDB());
        eliminarClase.EliminarClaseReal(id);
    }
    public void EditarClase(ClaseCronograma claseCronograma)
    {
        EditarClase editarClase = new EditarClase(new SportifyDB());
        editarClase.EditarClaseReal(claseCronograma);
    } 
}