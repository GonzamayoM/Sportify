using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("MercadoPago/webhook")]
public class MercadoPagoWebhookController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly PagarRestoPaymentService _pagarRestoPaymentService;
    private readonly UserManager<Usuario> _userManager;

    public MercadoPagoWebhookController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        PagarRestoPaymentService pagarRestoPaymentService,
        UserManager<Usuario> userManager)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _pagarRestoPaymentService = pagarRestoPaymentService;
        _userManager = userManager;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveNotification()
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync();

        using var payload = JsonDocument.Parse(string.IsNullOrWhiteSpace(rawBody) ? "{}" : rawBody);

        var query = Request.Query;
        string? type = query["type"].FirstOrDefault() ?? query["topic"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(type)
            && payload.RootElement.TryGetProperty("type", out var typeProp))
        {
            type = typeProp.GetString();
        }

        string? paymentId = query["id"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(paymentId)
            && payload.RootElement.TryGetProperty("data", out var dataProp)
            && dataProp.TryGetProperty("id", out var nestedIdProp))
        {
            paymentId = nestedIdProp.GetString();
        }

        if (string.IsNullOrWhiteSpace(paymentId) && payload.RootElement.TryGetProperty("id", out var idProp))
        {
            paymentId = idProp.GetString();
        }

        if (string.IsNullOrWhiteSpace(paymentId))
        {
            return Ok();
        }

        if (!string.IsNullOrWhiteSpace(type) && type is not "payment" and not "payment.created" and not "payment.updated")
        {
            return Ok();
        }

        var accessToken = _configuration["MercadoPago:AccessToken"];
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return StatusCode(500, new { message = "Falta configurar MercadoPago:AccessToken en appsettings.json." });
        }

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.GetAsync($"https://api.mercadopago.com/v1/payments/{paymentId}");
        if (!response.IsSuccessStatusCode)
        {
            return Ok();
        }

        var paymentJson = await response.Content.ReadFromJsonAsync<JsonElement>();
        if (paymentJson.ValueKind != JsonValueKind.Object)
        {
            return Ok();
        }

        var status = paymentJson.TryGetProperty("status", out var statusProp)
            ? statusProp.GetString()
            : null;

        string? preferenceId = null;
        if (paymentJson.TryGetProperty("preference_id", out var preferenceIdProp))
        {
            preferenceId = preferenceIdProp.GetString();
        }

        // si a la hora de llegar aca (el usuario presiono pagar) ya termino el timer, aborta
        if (_pagarRestoPaymentService.ShouldIgnorePreference(preferenceId))
        {
            return Ok();
        }

        // extrae datos desde metadata (opcional)
        int operation = 0;
        List<int> clasesRealIds = [];

        if (paymentJson.TryGetProperty("metadata", out var metadataProp) && metadataProp.ValueKind == JsonValueKind.Object)
        {
            if (metadataProp.TryGetProperty("operation", out var opProp))
            {
                if (opProp.ValueKind == JsonValueKind.Number && opProp.TryGetInt32(out var opInt))
                    operation = opInt;
                else if (opProp.ValueKind == JsonValueKind.String && int.TryParse(opProp.GetString(), out var opParsed))
                    operation = opParsed;
            }


            if (metadataProp.TryGetProperty("clase_real_ids", out var idsProp)
                && idsProp.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in idsProp.EnumerateArray())
                {
                    if (item.TryGetInt32(out var id))
                    {
                        clasesRealIds.Add(id);
                    }
                }
            }
        }

        var user = await _userManager.GetUserAsync(User);
            
        if (user == null)
        {
            return Unauthorized();
        }

        // si el pago fue exitoso, cambia el estado a aprobado para que el polling del frontend detenga el timer
        // ademas ejecuta el codigo de exito
        if (status == "approved")
        {
            _pagarRestoPaymentService.UpdatePreferenceStatusFromWebhook(preferenceId, "approved");

            if (clasesRealIds.Count == 0)
            {
                return Ok();
            }

            // Si la operación es "pagar resto" (1) ejecuta la lógica de marcar clases pagadas.
            if (operation == 1)
            {
                await _pagarRestoPaymentService.OnSuccessAsync(clasesRealIds);
            }
            else if (operation == 2)
            {
                await _pagarRestoPaymentService.OnSuccessSeniaAsync(clasesRealIds, user.Id);
            }

            return Ok();
        }


        // si por otro lado la operacion fue fail, tambien actualiza el estado para que el polling detenga el timer
        // y ejecuta la logica de fallo
        var isTerminalFailure = status is "rejected" or "cancelled";
        if (isTerminalFailure)
        {
            _pagarRestoPaymentService.UpdatePreferenceStatusFromWebhook(preferenceId, "failed");
            
            if (operation == 1)
            {
                await _pagarRestoPaymentService.OnFailAsync();
            }
            else if (operation == 2 && clasesRealIds.Count > 0)
            {
                await _pagarRestoPaymentService.OnFailSeniaAsync(clasesRealIds, user.Id);
            }

            return Ok();
        }

        return Ok();
    }
}