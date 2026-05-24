using Quartz;
using System;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Sportify.Server.Controllers;
using Sportify.Server.Service;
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
        
        _servicio.RestaurarClases();
        return Task.CompletedTask;
    }
}