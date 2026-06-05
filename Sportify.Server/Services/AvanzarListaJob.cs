using Quartz;
using Sportify.Server.Repositories;

namespace Sportify.Server.Services;

// Si el usuario no confirmo en 24 horas se le cancelera automaticamente
public class AvanzarListaJob : IJob
{

    private readonly TurnoRepo _turnoRepo;
    private readonly AvanzarListaService _servicio;

    public AvanzarListaJob(TurnoRepo turnoRepo, AvanzarListaService servicio)
    {
        _turnoRepo = turnoRepo;
        _servicio = servicio;
    }
    
    
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {

            int idClaseReal = context.JobDetail.JobDataMap.GetInt("idClaseReal");
            
            int? idUsuario = await _turnoRepo.SalirLista(idClaseReal,
                context.JobDetail.JobDataMap.GetInt("idUsuario"));

            if (idUsuario != null)
                await _servicio.Execute((int) idUsuario, idClaseReal);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}