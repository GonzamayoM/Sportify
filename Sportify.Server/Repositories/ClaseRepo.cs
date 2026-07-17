using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Dtos;
using Sportify.Server.Models;

namespace Sportify.Server.Repositories;

public class ClaseRepo
{

    private readonly SportifyDB _context;
    
    public ClaseRepo(SportifyDB context)
    {
        this._context = context;
    }
    
    // angel
    
    public async Task<bool> isProfesorAsignado(int userId, int claseId)
    {
        return await _context.ClaseReales.AnyAsync(cr => cr.Id == claseId && cr.UsuarioId == userId );

    }
    
    
    public async Task<bool> hasUsuarioAsistido(int userId, int claseId)
    {
        return await _context.ClaseHistorial.AnyAsync(ch=>ch.ClaseRealId == claseId && 
                                                            ch.UsuarioId == userId &&
                                                            ch.Asistio);
    }
    public async Task setearAsistencia(int userId, int claseId)
    {
        _context.ClaseHistorial.Add(new ClaseHistorial
        {
            UsuarioId = userId,
            ClaseRealId = claseId,
            Asistio = true 
        });

        await _context.SaveChangesAsync();
    }

    // gonza

    public async Task<ClaseCronogramaDTO[][]> GetClaseCronogramas(String? actividad, bool soloDisponibles)
    {
        DateTime limite = DateTime.Now.AddHours(168);
        var cult = CultureInfo.GetCultureInfo("es-ES");
        
        var query = _context.ClaseReales
            .Where(real => !real.Cancelado && real.Fecha > DateTime.Now && real.Fecha <= limite)
            .AsQueryable();
        
        if (!String.IsNullOrEmpty(actividad))
            query = query.Where(c=> c.NombreActividad == actividad)
                .AsQueryable();
        
        if (soloDisponibles)
            query = query.Where(c => c.Inscriptos < c.Cupo)
                .AsQueryable();

        query = query
                .OrderBy(c=> c.Fecha)
                .AsQueryable();

       return Enumerable.Range(1, 7)
           .Select(dia => query
               .Where(c => (int)c.Fecha.DayOfWeek + 1 == dia)
               .Select(c =>
                   new ClaseCronogramaDTO(
                       c.Id,
                       c.Inscriptos == c.Cupo,
                       c.Fecha.Day == DateTime.Now.Day,
                       c.Fecha.ToString("ddd d MMM", cult),
                       c.Fecha.ToString("t", cult),
                       c.NombreActividad,
                       c.Descripcion)
               )
               .ToArray()
           ).ToArray();


       // Comentado en honor al antiguo cronograma
       /*return Enumerable.Range(1, 7)
           .Select(dia => clases
               .Where( c=> (int)c.Fecha.DayOfWeek + 1 == dia)
               .GroupBy(cla => cla.Fecha.ToString("t", CultureInfo.GetCultureInfo("fr-FR")))
               .ToDictionary(
                   cla => cla.Key,
                   cla => cla.Select(c =>
                       new ClaseCronogramaDTO(c.Id, c.Inscriptos == c.Cupo, c.Fecha.Day == diahoy, c.Fecha.ToString("ddd d MMM", cult), c.Fecha.ToString("t", cult), c.NombreActividad, c.Descripcion)).ToList()
               )
           ).ToArray();*/

    }

    public async Task<bool> NotExisteClase(int clase)
    {
        return ! await _context.ClaseReales.AnyAsync(c => c.Id == clase && !c.Cancelado);
    }
    
    public async Task<int> GetCupo(int idClaseReal)
    {
        return await _context.ClaseReales.Where(c => c.Id == idClaseReal).Select(c => c.Cupo).FirstOrDefaultAsync();
    }

    public async Task<int> GetPosicionSiguiente(int idClaseReal)
    {
        return await _context.ClaseReales.Where(c=> c.Id == idClaseReal).Select(c => c.SigListaPos).FirstOrDefaultAsync();
    }
    
    public async Task<bool> VencioClase(int idClaseReal)
    {
        return ! await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.Fecha > DateTime.Now);
    }
    
    public async Task<bool> CanCancel(int idClaseReal)
    {
        return await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.Fecha <= DateTime.Now.AddHours(167));
    }
    
    public async Task<bool> IsClaseWeek(int idClaseReal)
    {
        return ! await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.Fecha < DateTime.Now.AddDays(7));
    }
    
    // Utilizado unicamente cuando alguien que esta en la primera posicion de la lista de espera sale
    // y no hay nadie mas adelante. Y cuando se cancela un turno y no hay nadie en la lista de espera
    // Usaar bajo una transaccion
    public async Task DecrementarInscriptos(int idClaseReal)
    {
        await _context.ClaseReales.Where(c => c.Id == idClaseReal && c.Inscriptos > 0)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Inscriptos, c => c.Inscriptos - 1));
    }
    
    public async Task<ClaseReal> GetClase(int idClaseReal)
    {
        return await _context.ClaseReales.FindAsync(idClaseReal);
    }

    public async Task<int> GetCronogramaId(int idClaseReal)
    {
        return await _context.ClaseReales
            .Where(c => c.Id == idClaseReal)
            .Select(c => c.ClaseCronogramaId)
            .FirstOrDefaultAsync();
    }
    
    public async Task<double> GetPrecio(int idClaseReal)
    {
        return await _context.ClaseReales.Where(c => c.Id == idClaseReal).Select(c => c.Precio).FirstOrDefaultAsync();
    }

    public async Task<bool> IsWithin48Hours(int idClaseReal)
    {
        DateTime fecha = await _context.ClaseReales.Where(c => c.Id == idClaseReal).Select(c => c.Fecha).FirstOrDefaultAsync();
        return (fecha - DateTime.Now).TotalHours <= 48;
    }
    
    // el hdp de emilio
    
    public List<ClaseCronograma> ClasesCronogramaActivas()
    {
        var clases = _context.ClaseCronogramas.Where(c => !c.Eliminado).ToList();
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
        return _context.ClaseReales.FirstOrDefault(c => c.Id == id && !c.Cancelado );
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
            clase.Inscriptos = claseReal.Inscriptos;
            clase.Fecha = claseReal.Fecha;
            clase.Cupo = claseReal.Cupo;
            _context.SaveChanges();
        }
        
      
    }
    
    public List<ClaseReal> ClasesRealesActivas()
    {
        
        var clases = _context.ClaseReales.Where(c => !c.Cancelado && c.Fecha.CompareTo(DateTime.Now) >= 0).ToList();
            return clases;
        
       
    }

    public List<ClaseReal> ClasesRealesActivasProfesor()
    {
        
       DateTime ahora = DateTime.Now;
    DateTime limiteInferior = ahora.AddHours(-0.5);  
    var clases = _context.ClaseReales
        .Where(c => !c.Cancelado && c.Fecha >= limiteInferior )
        .ToList();
        
    return clases;
       
    }
    
    public int AgregarClaseReal(ClaseReal claseReal)
    {
        int aux = _context.ClaseReales.Add(claseReal).Entity.Id;
        _context.SaveChanges();
        return aux;
    }
    
    public List<ClaseReal> getClasesReales(int id)
    {
        return _context.ClaseReales.Where( c => c.ClaseCronogramaId == id && 
                                           !c.Cancelado && 
                                           c.Fecha.CompareTo(DateTime.Now) >= 0).ToList(); 
                                           
    }
    
    public List<int> getClasesRealesMesActual(int cronoId, DateTime fechaClaseInicial)
    {
        return _context.ClaseReales.Where( c => c.ClaseCronogramaId == cronoId && 
                                           !c.Cancelado && 
                                           c.Fecha.Month == fechaClaseInicial.Month).Select(c=>c.Id).ToList(); 
                                           
    }

    public async Task<List<int>> GetClasesRealesReservadas(int cronoId, int userId, DateTime vencimiento)
    {
        return await _context.Anotados.Where(a=>a.Clase.ClaseCronogramaId == cronoId &&
                                    a.UsuarioId == userId && 
                                    a.EstadoInscripcion == Enums.EstadoInscripcion.reservado &&
                                    a.Clase.Fecha.Month == vencimiento.Month).Select(a=>a.ClaseRealId).ToListAsync();
    }

    public async Task<bool> isSemanaActualOcupada(String nombreActividad, DateTime fechaClaseInicial)
    {
        return await _context.ClaseReales.AnyAsync(cr => cr.NombreActividad == nombreActividad && 
                                                    !cr.Cancelado && 
                                                    cr.Fecha == fechaClaseInicial &&
                                                    cr.Inscriptos >= cr.Cupo);
    }
    public async Task<bool> isSemanaSiguienteOcupada(String nombreActividad, DateTime fechaClaseInicial)
    {
        DateTime sigSemana = fechaClaseInicial.AddDays(7);
        Console.WriteLine("sem " + sigSemana);
        return await _context.ClaseReales.AnyAsync(cr => cr.NombreActividad == nombreActividad &&
                                                    !cr.Cancelado &&
                                                    cr.Fecha == sigSemana &&
                                                    cr.Inscriptos >= cr.Cupo);
    }
    
    public async Task<double> calcularPrecioMesCompleto(int[] idsClaseReal, DateTime fechaInicial, int userId)
    {
        return await _context.ClaseReales
            .Where(cr => idsClaseReal.Contains(cr.Id) &&
                         cr.Fecha.Month == fechaInicial.Month &&
                         !cr.Cancelado &&
                         !_context.Anotados.Any(a => a.ClaseRealId == cr.Id && a.UsuarioId == userId))
            .Select(cr => cr.Precio)
            .SumAsync();
    } 
    public async Task<double> calcularPrecioDesdeFechaInicial(int[] idsClaseReal, DateTime fechaInicial, int userId)
    {
        Console.Write(idsClaseReal.Count());
        Console.Write(fechaInicial);
        return await _context.ClaseReales.Where(cr=>idsClaseReal.Contains(cr.Id) &&
                                          cr.Fecha.Month == fechaInicial.Month && cr.Fecha >= fechaInicial &&
                                          !cr.Cancelado &&
                                          !_context.Anotados.Any(a => a.ClaseRealId == cr.Id && a.UsuarioId == userId))
                                    .Select(cr=>cr.Precio)
                                    .SumAsync();
    } 

    public async Task<double> calcularPrecioMesCompletoRenovacion(int[] idsClaseReal, int userId)
    {
        return await _context.ClaseReales.Where(cr=>idsClaseReal.Contains(cr.Id) && !cr.Cancelado &&
                                            !_context.Anotados.Any(a => a.ClaseRealId == cr.Id && a.UsuarioId == userId))
                                    .Select(cr=>cr.Precio)
                                    .SumAsync();
    } 
    public async Task<double> calcularPrecioDesdeFechaActualRenovacion(int[] idsClaseReal, int userId)
    {
        return await _context.ClaseReales.Where(cr=>idsClaseReal.Contains(cr.Id) &&
                                          cr.Fecha >= DateTime.Today &&
                                          !cr.Cancelado && 
                                          !_context.Anotados.Any(a => a.ClaseRealId == cr.Id && a.UsuarioId == userId))
                                    .Select(cr=>cr.Precio)
                                    .SumAsync();
    } 

    // obtiene la id de la claseCronograma correspondiente a la claseReal recivida
    public async Task<int> getIdClaseCronograma(int claseRealId)
    {
        return await _context.ClaseReales.Where(cr => cr.Id == claseRealId).Select(cr => cr.ClaseCronogramaId).FirstOrDefaultAsync();        
    }



    public List<ClaseReal> getClasesOrdenadas(int id)
    {
        return _context.ClaseReales.Where(c => c.ClaseCronogramaId == id && c.Fecha.CompareTo(DateTime.Now) >= 0 && c.Cancelado==false).OrderBy(c => c.Fecha).ToList();
    }
    
    public List<ClaseCronograma> ClasesCronogramaEliminadas()
    {
        return _context.ClaseCronogramas.Where(c => c.Eliminado).ToList();
    }
    public List<ClaseReal> ClasesRealesEliminadas()
    {
        return _context.ClaseReales.Where(c => c.Cancelado).ToList();
    }
    public List<ClaseReal> ClasesPasadas()
    {
         return _context.ClaseReales.Where(c => c.Fecha.CompareTo(DateTime.Now) < 0 && c.Cancelado==false).ToList();
    }    
     public List<ClaseReal> ClasesPasadasprof()
    {
        DateTime haceMediaHora = DateTime.Now.AddMinutes(-30);
         return _context.ClaseReales.Where(c => c.Fecha < haceMediaHora && c.Cancelado==false).ToList();
    }      
}