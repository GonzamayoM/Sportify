
using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;


public class ClassRepo
{
    private readonly SportifyDB _context;
    public ClassRepo(SportifyDB context)
    {
        _context = context;
    }
    public List<ClaseCronograma> ClasesActivas()
    {
        var clases = _context.ClaseCronogramas.Where(c => !c.Eliminado).ToList();
            return clases;
    }
    public ClaseCronograma ObtenerClasePorId(int id)
    {
        return _context.ClaseCronogramas.FirstOrDefault(c => c.Id == id && !c.Eliminado);
    }
    public void EliminarClase(int id)
    {
        var clase = _context.ClaseCronogramas.Find(id);
        if (clase != null)
        {
            clase.Eliminado = true;
            var clases = _context.ClaseReales.Where(c => c.ClaseCronogramaId == clase.Id && c.Fecha.CompareTo(DateTime.Now) >= 0).ToList();
            if (clases != null)
            {
                foreach (var claseReal in clases)
                {
                    claseReal.Cancelado = true;
                }
            }
            _context.SaveChanges();
        }

    }
    public void AgregarClase(ClaseCronograma claseCronograma)
    {
        _context.ClaseCronogramas.Add(claseCronograma);
        _context.SaveChanges();
    }
    public void EditarClaseReal(ClaseCronograma claseCronograma)
    {
        var clase = _context.ClaseCronogramas.Find(claseCronograma.Id);
        if (clase != null)
        {
            clase.Dia = claseCronograma.Dia;
            clase.Hora = claseCronograma.Hora;
            clase.UsuarioId = claseCronograma.UsuarioId;
            _context.SaveChanges();
        }
    }
    public void CancelarClaseReal(ClaseReal claseReal)
    {
        var clase = _context.ClaseReales.Find(claseReal.Id);
        if (clase != null)
        {
            clase.Cancelado = true;
            _context.SaveChanges();
        }
    }
    public ClaseReal ObtenerClaseRealPorId(int id)
    {
        return _context.ClaseReales.FirstOrDefault(c => c.Id == id && !c.Cancelado && c.Fecha.CompareTo(DateTime.Now) >= 0);
    }
}