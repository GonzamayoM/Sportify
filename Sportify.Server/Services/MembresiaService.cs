using Sportify.Server.Repositories;
using System.Collections.Concurrent;
using Sportify.Server.Models;
namespace Sportify.Server.Services;

public class MembresiaService
{
    private readonly AnotadosRepo _anotadosRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly EmailService _emailService;

    public MembresiaService(ClaseRepo claseRepo, AnotadosRepo anotadosRepo, EmailService emailService)
    {
        _claseRepo = claseRepo;
        _anotadosRepo = anotadosRepo;
        _emailService = emailService;
    }

    public async Task crearMembresia(int[] idClasesReales, DateTime fechaClaseInicial, int userId)
    {
        // obtengo el cronogramaId de la primer id de idClasesReales
        int idCrono = await _claseRepo.getIdClaseCronograma(idClasesReales[0]);
        await _anotadosRepo.crearMembresia(userId, idCrono, fechaClaseInicial);

        await _anotadosRepo.marcarClasesComoCompletas(idClasesReales, userId);
    }
    public async Task<bool> verificarMembresia(int[] idClasesReales, int userId)
    {
        int idCrono = await _claseRepo.getIdClaseCronograma(idClasesReales[0]);
        return _anotadosRepo.verificarMembresia(userId, idCrono);
    }

}