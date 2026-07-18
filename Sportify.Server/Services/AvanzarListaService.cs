using Quartz;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

namespace Sportify.Server.Services;

public class AvanzarListaService
{
    private readonly UsuarioRepo _usuarioRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly EmailService _emailService;

    public AvanzarListaService(UsuarioRepo usuarioRepo, EmailService emailService, ClaseRepo claseRepo)
    {
        _usuarioRepo = usuarioRepo;
        _emailService = emailService;
        _claseRepo = claseRepo;
    }

    public async Task Execute(int idUsuario, int idClaseReal)
    {
        try
        {
            
            // Comentado en honor al tiempo perdido en crear esto
            
            /*var builder = JobBuilder.Create<AvanzarListaJob>()
                .WithIdentity("AvanzarListaJob-U" + idUsuario + "-C" + idClaseReal, "AvanzarListaService")
                .UsingJobData("idUsuario", idUsuario)
                .UsingJobData("idClaseReal", idClaseReal)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity("AvanzarListaTrigger-U" + idUsuario + "-C" + idClaseReal, "AvanzarListaService")
                .StartAt(DateTimeOffset.Now.AddDays(1))
                .Build();

            _scheduler.GetScheduler().Result.ScheduleJob(builder, trigger);*/
            
            Console.WriteLine(idUsuario);
            Console.WriteLine(idClaseReal);
            Usuario usuario = _usuarioRepo.getUsuario(idUsuario);
            ClaseReal clase = await _claseRepo.GetClase(idClaseReal);
            
            await _emailService.MandarMensajeConfirmarLista(usuario.Email, usuario.Nombre, usuario.Apellido, clase.NombreActividad, clase.Fecha);
            
        }
        catch (Exception e)
        {
            Console.WriteLine("ERROR ENORME MIO EN AVANZR LISTA SERVICIO: "+ e.Message);
        }
        
    }
    
}