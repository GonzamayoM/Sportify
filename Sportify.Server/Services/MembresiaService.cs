using Sportify.Server.Repositories;
using System.Collections.Concurrent;
using Sportify.Server.Models;
namespace Sportify.Server.Services;

public class MembresiaService
{
    private readonly AnotadosRepo _anotadosRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly TurnoRepo _turnoRepo;
    private readonly EmailService _emailService;

    public MembresiaService(TurnoRepo turnoRepo, ClaseRepo claseRepo, AnotadosRepo anotadosRepo, EmailService emailService)
    {
        _claseRepo = claseRepo;
        _anotadosRepo = anotadosRepo;
        _emailService = emailService;
        _turnoRepo = turnoRepo;
    }

    public async Task<Membresia> crearMembresia(int[] idClasesReales, DateTime fechaClaseInicial, int userId)
    {
        // obtengo el cronogramaId de la primer id de idClasesReales
        int idCrono = await _claseRepo.getIdClaseCronograma(idClasesReales[0]);
        Membresia mem = await _anotadosRepo.crearMembresia(userId, idCrono, fechaClaseInicial);

        await _anotadosRepo.marcarClasesComoCompletas(idClasesReales, userId);

        return mem;
    }

    public async Task<Membresia> renovarMembresia(int[] idClasesReales, int userId)
    {
        // obtengo el cronogramaId de la primer id de idClasesReales
        int idCrono = await _claseRepo.getIdClaseCronograma(idClasesReales[0]);
        Membresia mem = await _anotadosRepo.renovarMembresia(userId, idCrono);

        await _anotadosRepo.marcarClasesComoCompletas(idClasesReales, userId);

        return mem;
    }

    public async Task<bool> verificarMembresia(int[] idClasesReales, int userId)
    {
        int idCrono = await _claseRepo.getIdClaseCronograma(idClasesReales[0]);
        return _anotadosRepo.verificarMembresia(userId, idCrono);
    }
    // top 10 metodos que seguramente hice mas complejo de lo que deberia ser:
    public async Task<bool> reservarMesSiguiente(int userId, int claseRealId)
    {
        int cronoId = await _claseRepo.getIdClaseCronograma(claseRealId);
        DateTime vencimiento = await _anotadosRepo.getVencimientoMembresia(userId, cronoId);

        // solo se puede reservar el mes siguiente si el usuario esta en el mes anterior al mes que quiere reservar
        // el mes a reservar siempre va a ser el mes de vencimiento de la membresia
        if (!(DateTime.Today.Month == vencimiento.AddDays(-1).Month))
        {
            return false;
        }

        // le paso la fecha de vencimiento porque la membresia vence el primer dia del siguiente mes al mes en que compramos la membresia
        List<int> clasesReales = _claseRepo.getClasesRealesMesActual(cronoId, vencimiento);

        foreach (int id in clasesReales)
        {
            _turnoRepo.reservarClasesMembresia(userId, id);
        }
        return true;
    }

}