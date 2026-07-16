using Quartz;
using Sportify.Server.Repositories;

namespace Sportify.Server.Services;

public class ClaseHistorialJob
{

    private readonly AnotadosRepo _anotadosRepo;

    public ClaseHistorialJob(AnotadosRepo anotadosRepo)
    {
        _anotadosRepo = anotadosRepo;
    }
    
    public async Task Execute(int idClaseReal)
    {
        await _anotadosRepo.CreateAllNoAsistido(idClaseReal);
    }
    
}