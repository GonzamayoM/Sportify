using Sportify.Server.Repositories;
using System.Collections.Concurrent;
using Sportify.Server.Models;
namespace Sportify.Server.Services;

public class PagarRestoPaymentService
{
    private readonly PagarRestoRepo _pagarRestoRepo;
    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly EmailService _emailService;
    private readonly ConcurrentDictionary<string, string> _preferenceStates = new();
    private readonly ConcurrentDictionary<string, byte> _processedPayments = new();
    private readonly ConcurrentDictionary<int, string> _userPaymentStates = new();

    public PagarRestoPaymentService(PagarRestoRepo pagarRestoRepo, PagarSeniaRepo pagarSeniaRepo, EmailService emailService)
    {
        _pagarRestoRepo = pagarRestoRepo;
        _pagarSeniaRepo = pagarSeniaRepo;
        _emailService = emailService;
    }

    public Task OnSuccessAsync(List<int> claseRealIds, int userId)
    {
        return _pagarRestoRepo.SetClasesPagadas(claseRealIds, userId);
    }
    public async Task OnSuccessSeniaAsync(List<int> claseRealIds, Usuario user)
    {
        await _pagarSeniaRepo.SetClasesSeniadas(claseRealIds, user.Id);

        if (await _pagarSeniaRepo.GetRecargo(user.Id)){
            // Te pongo el primero pq es IMPOSIBLE que señes mas de una clase en una misma peticion -gonza 
            // boludito -angel
            await _pagarSeniaRepo.marcarRecargo(user.Id, claseRealIds.First());
            await _pagarSeniaRepo.reducirPenalizaciones(user.Id);
        }

        // obtiene clases en base a la lista recivida 
        List<ClaseReal> clases = await _pagarSeniaRepo.GetClases(claseRealIds);
        // envia email
        await _emailService.MandarMensajePagoSeniaCorrecto(user.Email, user.Nombre, user.Apellido, clases);
    }

    public Task OnFailAsync()
    {
        return Task.CompletedTask;
    }
     public Task OnFailSeniaAsync(List<int> claseRealIds, int userId)
    {
        return _pagarSeniaRepo.onPagoSeniaFail(claseRealIds, userId);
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

    public void UpdateUserPaymentStatusFromWebhook(int userId, string status)
    {
        _userPaymentStates.AddOrUpdate(userId, status, (_, currentStatus) => currentStatus == "ignored" ? currentStatus : status);
    }

    public bool TryMarkPaymentAsProcessed(string? paymentId)
    {
        if (string.IsNullOrWhiteSpace(paymentId))
        {
            return false;
        }

        return _processedPayments.TryAdd(paymentId, 0);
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

    public string GetCurrentUserPaymentStatus(int userId)
    {
        return _userPaymentStates.TryGetValue(userId, out var status)
            ? status
            : "pending";
    }

    public double GetPrecioClases(int[] claseRealIds)
    {
        return _pagarRestoRepo.GetPrecioClases(claseRealIds);

    }

    public bool GetRecargo(int userId, int claseId)
    {
        return _pagarRestoRepo.GetRecargo(userId, claseId);
    }
}