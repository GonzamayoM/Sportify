
using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
namespace Sportify.Server.Repositories;

public class ClassRepo
{
    private readonly SportifyDB _context;
    public ClassRepo(SportifyDB context)
    {
        _context = context;
    }
    public List<ClaseCronograma> ClasesCronogramaActivas()
    {
        var clases = _context.ClaseCronogramas.Where(c => c.Eliminado == false).ToList();
            return clases;
      
    }
    public ClaseCronograma ObtenerClaseCronogramaPorId(int id)
    {
       
        return _context.ClaseCronogramas.FirstOrDefault(c => c.Id == id && !c.Eliminado);
        
      
    }
    public void EliminarClaseCronograma(int id)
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
    public void AgregarClaseCronograma(ClaseCronograma claseCronograma)
    {
       
        _context.ClaseCronogramas.Add(claseCronograma);
        _context.SaveChanges();
        
       
    }
    public void EditarClaseCronograma(ClaseCronograma claseCronograma)
    {
       
        var clase = _context.ClaseCronogramas.Find(claseCronograma.Id);
        if (clase != null)
        {
            clase.Dia = claseCronograma.Dia;
            clase.Hora = claseCronograma.Hora;
            clase.UsuarioId = claseCronograma.UsuarioId;
            clase.NombreActividad = claseCronograma.NombreActividad;
            clase.Descripcion = claseCronograma.Descripcion;
            clase.Precio = claseCronograma.Precio;
            clase.Cupo = claseCronograma.Cupo;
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
    public void EditarClaseReal(ClaseReal claseReal)
    {
      
        var clase = _context.ClaseReales.Find(claseReal.Id);
        if (clase != null)
        {
            clase.Fecha = claseReal.Fecha;
            clase.UsuarioId = claseReal.UsuarioId;
            clase.NombreActividad = claseReal.NombreActividad;
            clase.Descripcion = claseReal.Descripcion;
            clase.Precio = claseReal.Precio;
            clase.Fecha = claseReal.Fecha;
            _context.SaveChanges();
        }
        
      
    }
    public List<ClaseReal> ClasesRealesActivas()
    {
        
        var clases = _context.ClaseReales.Where(c => !c.Cancelado && c.Fecha.CompareTo(DateTime.Now) >= 0).ToList();
            return clases;
        
       
    }
    public void AgregarClaseReal(ClaseReal claseReal)
    {
        _context.ClaseReales.Add(claseReal);
        _context.SaveChanges();
        
    }

    public List<ClaseReal> getClasesReales(int id)
    {
        return _context.ClaseReales.Where( c => c.ClaseCronogramaId == id).ToList();
    }
    public List<ClaseReal> getClasesOrdenadas(int id)
    {
        return _context.ClaseReales.Where(c => c.ClaseCronogramaId == id && c.Fecha.CompareTo(DateTime.Now) >= 0).OrderBy(c => c.Fecha).ToList();
    }


}