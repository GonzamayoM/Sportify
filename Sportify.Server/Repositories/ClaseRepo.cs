using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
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

    public Task<List<ClaseCronograma>> GetClaseCronogramas()
    {
        return _context.ClaseCronogramas.Where(cronograma => !cronograma.Eliminado).ToListAsync();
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