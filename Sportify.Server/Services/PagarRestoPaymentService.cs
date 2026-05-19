using Sportify.Server.Repositories;
using System.Collections.Concurrent;

namespace Sportify.Server.Services;

public class PagarRestoPaymentService
{
    private readonly PagarRestoRepo _pagarRestoRepo;
    private readonly PagarSeñaRepo _pagarSeñaRepo;
    private readonly ConcurrentDictionary<string, string> _preferenceStates = new();

    public PagarRestoPaymentService(PagarRestoRepo pagarRestoRepo, PagarSeñaRepo pagarSeñaRepo)
    {
        _pagarRestoRepo = pagarRestoRepo;
        _pagarSeñaRepo = pagarSeñaRepo;
    }

    public Task OnSuccessAsync(List<int> claseRealIds)
    {
        return _pagarRestoRepo.SetClasesPagadas(claseRealIds);
    }
    public Task OnSuccessSeñaAsync(List<int> claseRealIds)
    {
        return _pagarSeñaRepo.SetClasesSeñadas(claseRealIds);
    }

    public Task OnFailAsync()
    {
        return Task.CompletedTask;
    }
     public Task OnFailSeñaAsync(List<int> claseRealIds, int userId)
    {
        return _pagarSeñaRepo.onPagoSeñaFail(claseRealIds, userId);
    }
    // esto se llama cuando el timer se termina y la operacion falla, le va a indicar al webhook que aborte 
    public Task OnFailAsync(string preferenceId)
    {
        if (!string.IsNullOrWhiteSpace(preferenceId))
        {
            _preferenceStates[preferenceId] = "ignored";
        }

        return Task.CompletedTask;
    }
    // esto es llamado por el webhook para saber si tiene que abortat o no
    public bool ShouldIgnorePreference(string? preferenceId)
    {
        return GetPreferenceStatus(preferenceId) == "ignored";
    }
    // esto es llamado por el webhook para indicar el estado en el que termino el pago
    public void UpdatePreferenceStatusFromWebhook(string? preferenceId, string status)
    {
        if (string.IsNullOrWhiteSpace(preferenceId))
        {
            return;
        }

        _preferenceStates.AddOrUpdate(
            preferenceId,
            status,
            (_, currentStatus) => currentStatus == "ignored" ? currentStatus : status);
    }
    // Esto es leido por el polling del frontend para terminar con el timer o no, dependiendo del estado en el que resultase el pago desde mp
    public string GetPreferenceStatus(string? preferenceId)
    {
        if (string.IsNullOrWhiteSpace(preferenceId))
        {
            return "unknown";
        }

        return _preferenceStates.TryGetValue(preferenceId, out var status)
            ? status
            : "pending";
    }

    public double GetPrecioClases(int[] claseRealIds)
    {
        Console.WriteLine("osea que aca llega como minimo");
        return _pagarRestoRepo.GetPrecioClases(claseRealIds);

    }

    public bool GetRecargo(int userId)
    {
        return _pagarRestoRepo.GetRecargo(userId);
    }
}