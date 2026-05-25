using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Dtos;
using Sportify.Server.Enums;
using Sportify.Server.Models;

namespace Sportify.Server.Repositories;

public class ClaseRepo
{

    private readonly SportifyDB _context;
    
    public ClaseRepo(SportifyDB context)
    {
        this._context = context;
    }
    
    
    public async Task<List<ClaseCronogramaDTO>> GetClaseCronogramas(String? actividad, bool semanal, bool soloDisponibles)
    {
        int diahoy = DateTime.Now.Day;
        var cult = CultureInfo.GetCultureInfo("es-ES");
        
        var query = _context.ClaseReales
            .Where(real => !real.Cancelado)
            .AsQueryable();
        
        if (actividad != null && actividad.Length != 0)
            query = query.Where(c=> c.NombreActividad == actividad);
        
        if (semanal)
            query = query.Where(c => (c.Fecha.Day - diahoy <= 7 && c.Fecha.Day - diahoy >= 0));
        
        
        if (soloDisponibles)
            query = query.Where(c => c.Inscriptos < c.Cupo);

        return await query
                .OrderBy(c=> c.Fecha)
                .Select(c=>
                    new ClaseCronogramaDTO(
                        c.Id,
                        c.Inscriptos == c.Cupo,
                        c.Fecha.Day == diahoy,
                        c.Fecha.ToString("ddd d MMM", cult),
                        c.Fecha.ToString("t", cult),
                        c.NombreActividad,
                        c.Descripcion))
                .ToListAsync();

        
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
        return ! await _context.ClaseReales.AnyAsync(c => c.Id == clase);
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
    
    
    public void crearclasepqelwachindeemiliotardaunabanda(ClaseReal clase)
    {
        _context.ClaseReales.Add(clase);
        _context.SaveChanges();
    }
    
    public ClaseCronograma AddUsuario()
    {

        Usuario u = new Usuario
        {
            Rol = Rol.admin,
            Nacimiento = DateTime.Now,
            Genero = Genero.masculino,
            Eliminado = false
        };
        
        _context.Usuarios.Add(u);
        
        ClaseCronograma id = _context.ClaseCronogramas.Add(new ClaseCronograma
        {
            Dia = Dia.lunes,
            Eliminado = false,
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            NombreActividad = "Yoga",
            Cupo = 20,
            Usuario =u
        }).Entity;
        _context.SaveChanges();
        Console.Write("SE CREO UNA CLASE");
        return id;
    }

}