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
    
    
    public async Task<Dictionary<String, List<ClaseCronogramaDTO>>[]> GetClaseCronogramas(String actividad)
    {
        int diahoy = DateTime.Now.Day;

        
        var clases = await _context.ClaseReales
            .Where(real => !real.Cancelado && real.NombreActividad == actividad &&
                           (real.Fecha.Day - diahoy <= 7 && real.Fecha.Day - diahoy >= 0))
            
            .ToListAsync();


        return Enumerable.Range(1, 7)
            .Select(dia => clases
                .Where( c=> (int)c.Fecha.DayOfWeek + 1 == dia)
                .GroupBy(cla => cla.Fecha.ToString("t", CultureInfo.GetCultureInfo("fr-FR")))
                .ToDictionary(
                    cla => cla.Key,
                    cla => cla.Select(c =>
                        new ClaseCronogramaDTO(c.Id, c.Inscriptos == c.Cupo, c.Fecha.Day == diahoy)).ToList()
                )
            ).ToArray();

    }

    public Task<ClaseReal?> GetClaseReal(int clase)
    {
        return _context.ClaseReales.Where(c => c.Id == clase).FirstOrDefaultAsync();
    }

    public void crearclasepqelwachindeemiliotardaunabanda(ClaseCronograma clase)
    {
        _context.ClaseCronogramas.Add(clase);
        _context.SaveChanges();
    }
    
    public void AddClaseCronograma()
    {

        Usuario u = new Usuario
        {
            Rol = Rol.admin,
            Nacimiento = DateTime.Now,
            Genero = Genero.hombre,
            Eliminado = false
        };
        
        _context.Usuarios.Add(u);
        
        _context.ClaseCronogramas.Add(new ClaseCronograma
        {
            Dia = Dia.lunes,
            Eliminado = false,
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            NombreActividad = "Yoga",
            Cupo = 20,
            Usuario =u
        });
        _context.SaveChanges();
        Console.Write("SE CREO UNA CLASE");
    }

}