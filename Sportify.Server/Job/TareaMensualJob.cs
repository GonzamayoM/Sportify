using Quartz;
using Sportify.Server.Services;
namespace Sportify.Server.Job;
using Sportify.Server.Models;
using Sportify.Server.Enums;
using Sportify.Server.Context;
public class TareaMensualJob : IJob
{
    private readonly ServicioMensual _servicio;

    public TareaMensualJob(ServicioMensual servicio)
    {
        _servicio=servicio;
    }
    public Task Execute(IJobExecutionContext nose)
    {
     try{   
        _servicio.RestaurarClases();

        _servicio.ReservarClasesMembresia();

        return Task.CompletedTask;
     }
     catch(Exception ex)
     {
        Console.WriteLine($"Error al ejecutar la tarea mensual: {ex.Message}");
        return Task.CompletedTask;
     }
    }
}