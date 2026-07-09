using Sportify.Server.Context;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using Microsoft.CodeAnalysis;
namespace Sportify.Server.Services;
public class ServicioMensual
{
    private SportifyDB _context;
    public ServicioMensual(SportifyDB context)
    {
        this._context=context;
    }
    
    public void RestaurarClases()
    {
        List<ClaseCronograma> clasesaCrear= _context.ClaseCronogramas.Where( c => !c.Eliminado ).ToList();
        //agregue el reinicio de penalizaciones al metodo mensual 
        clasesaCrear.ForEach(c => this.CrearClasesReales(c));
        List<Usuario> users= _context.Usuarios.ToList();
        foreach (Usuario user in users)
        {
            Acreditacion acre= _context.Acreditaciones.FirstOrDefault(a => a.UsuarioId == user.Id );
            acre.Penalizaciones=0;
        }
         _context.SaveChanges();
    }
    
    private void CrearClasesReales(ClaseCronograma claseCronograma)
    {   
        DayOfWeek? diaObjetivo = ObtenerDayOfWeek(claseCronograma.Dia);
        if (diaObjetivo != null){
        DateTime hoy = DateTime.Today;
        int añoActual = hoy.Year;
        int mesActual = hoy.Month + 1;
        if (mesActual == 13)
            {
                mesActual=1;
                añoActual++;
            }
        int ultimoDiaMes = DateTime.DaysInMonth(añoActual, mesActual);
        for (int dia = 1; dia <= ultimoDiaMes; dia++)
        {
            DateTime fechaEvaluar = new DateTime(añoActual, mesActual, dia);
            if (fechaEvaluar.DayOfWeek == diaObjetivo.Value)
            {
                DateTime fechaYHoraClase = new DateTime(añoActual, mesActual, dia, claseCronograma.Hora.Hour, claseCronograma.Hora.Minute, 0);
                ClaseReal nuevaClase = new ClaseReal(claseCronograma.NombreActividad,claseCronograma.Descripcion,claseCronograma.Precio,claseCronograma.Cupo,claseCronograma.UsuarioId,fechaYHoraClase,claseCronograma.Id);
                _context.ClaseReales.Add(nuevaClase);
            }
        }
        _context.SaveChanges();
         }
    }
    
    private DayOfWeek? ObtenerDayOfWeek(Dia dia)
    {
        
    if (dia==Dia.domingo){ return DayOfWeek.Sunday;}
    if (dia==Dia.lunes) {return DayOfWeek.Monday;}
    if (dia==Dia.martes) return DayOfWeek.Tuesday;
    if (dia==Dia.miercoles) return DayOfWeek.Wednesday;
    if (dia==Dia.jueves) return DayOfWeek.Thursday;
    if (dia==Dia.viernes) return DayOfWeek.Friday;
    if (dia==Dia.sabado) return DayOfWeek.Saturday;
    return null;
        
    }
}