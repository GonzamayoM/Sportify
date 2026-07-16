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
    private readonly MembresiaService _membresiaService;
    
    private readonly UserManager<Usuario> _userManager;
    private readonly PagarCompletoService _pagarCompletoService;

    public MercadoPagoWebhookController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        PagarRestoPaymentService pagarRestoPaymentService,
        UserManager<Usuario> userManager,
        MembresiaService membresiaService,
        PagarCompletoService pagarCompletoService)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _pagarRestoPaymentService = pagarRestoPaymentService;
        _userManager = userManager;
        _membresiaService = membresiaService;
        _pagarCompletoService = pagarCompletoService;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveNotification()
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync();

        Console.WriteLine($"MP webhook recibido. Method={Request.Method}, Path={Request.Path}, Query={Request.QueryString}, Body={rawBody}");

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
            Console.WriteLine($"MP webhook ignorado: no se pudo resolver paymentId. Type={type}");
            return Ok();
        }

        if (!string.IsNullOrWhiteSpace(type) && type is not "payment" and not "payment.created" and not "payment.updated")
        {
            Console.WriteLine($"MP webhook ignorado: type no soportado ({type}). paymentId={paymentId}");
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
            Console.WriteLine($"MP webhook ignorado: no se pudo leer el pago {paymentId} desde Mercado Pago.");
            return Ok();
        }

        int? userId = null;
        if (paymentJson.TryGetProperty("metadata", out var metadataProp) && metadataProp.ValueKind == JsonValueKind.Object)
        {
            if (metadataProp.TryGetProperty("user_id", out var userIdProp))
            {
                if (userIdProp.ValueKind == JsonValueKind.Number && userIdProp.TryGetInt32(out var parsedUserId))
                {
                    userId = parsedUserId;
                }
                else if (userIdProp.ValueKind == JsonValueKind.String && int.TryParse(userIdProp.GetString(), out var parsedUserIdString))
                {
                    userId = parsedUserIdString;
                }
            }
        }

        if (userId == null && paymentJson.TryGetProperty("external_reference", out var externalReferenceProp))
        {
            var externalReference = externalReferenceProp.GetString();
            const string prefix = "sportify-user-";

            if (!string.IsNullOrWhiteSpace(externalReference) && externalReference.StartsWith(prefix) && int.TryParse(externalReference[prefix.Length..], out var parsedExternalUserId))
            {
                userId = parsedExternalUserId;
            }
        }

        if (userId == null)
        {
            Console.WriteLine($"MP webhook ignorado: no se pudo resolver el usuario para paymentId={paymentId}.");
            return Ok();
        }

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
        {
            Console.WriteLine($"MP webhook ignorado: usuario no encontrado para userId={userId.Value}, paymentId={paymentId}.");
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

        Console.WriteLine($"MP payment detail: status={status}, preferenceId={preferenceId}, userId={userId}, type={type}, paymentId={paymentId}");

        if (!_pagarRestoPaymentService.TryMarkPaymentAsProcessed(paymentId))
        {
            Console.WriteLine($"MP webhook duplicado ignorado: paymentId={paymentId}, preferenceId={preferenceId}, status={status}");
            return Ok();
        }

        // si a la hora de llegar aca (el usuario presiono pagar) ya termino el timer, aborta
        if (_pagarRestoPaymentService.ShouldIgnorePreference(preferenceId))
        {
            Console.WriteLine($"MP webhook ignorado: preferenceId={preferenceId} marcado como ignored.");
            return Ok();
        }

        // extrae datos desde metadata (opcional)
        int operation = 0;
        List<int> clasesRealIds = [];
        DateTime fechaClaseInicial = DateTime.Today;

        if (paymentJson.TryGetProperty("metadata", out var metadataProp2) && metadataProp2.ValueKind == JsonValueKind.Object)
        {
            if (metadataProp2.TryGetProperty("operation", out var opProp))
            {
                if (opProp.ValueKind == JsonValueKind.Number && opProp.TryGetInt32(out var opInt))
                    operation = opInt;
                else if (opProp.ValueKind == JsonValueKind.String && int.TryParse(opProp.GetString(), out var opParsed))
                    operation = opParsed;
            }

            if (metadataProp2.TryGetProperty("fechaClaseInicial", out var fechaProp))
            {
                if (fechaProp.ValueKind == JsonValueKind.String && DateTime.TryParse(fechaProp.GetString(), out var fechaParsed))
                {
                    fechaClaseInicial = fechaParsed;
                }
                else if (fechaProp.ValueKind == JsonValueKind.Number && fechaProp.TryGetInt64(out var fechaUnixMs))
                {
                    fechaClaseInicial = DateTimeOffset.FromUnixTimeMilliseconds(fechaUnixMs).DateTime;
                }
            }


            if (metadataProp2.TryGetProperty("clase_real_ids", out var idsProp)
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

        // si el pago fue exitoso, cambia el estado a aprobado para que el polling del frontend detenga el timer
        // ademas ejecuta el codigo de exito
        if (status == "approved")
        {
            Console.WriteLine("SE EJECUTO EL APPROVED DE MP");
            _pagarRestoPaymentService.UpdatePreferenceStatusFromWebhook(preferenceId, "approved");
            _pagarRestoPaymentService.UpdateUserPaymentStatusFromWebhook(user.Id, "approved");
            Console.WriteLine("PASO");
            if (clasesRealIds.Count == 0)
            {
                
                Console.WriteLine("Entro donde no deberia entrar");
                return Ok();
            }

            // Si la operación es "pagar resto" (1) ejecuta la lógica de marcar clases pagadas.
            switch (operation)
            {
                case 1: {
                    await _pagarRestoPaymentService.OnSuccessAsync(clasesRealIds, user.Id);
                    break;
                }
                case 2: {
                    Console.WriteLine("Entro a op 2");
                    await _pagarRestoPaymentService.OnSuccessSeniaAsync(clasesRealIds, user);
                    Console.WriteLine("paso payment de op 2");
                    break;
                }
                case 3:
                case 4: {
                    await _pagarCompletoService.OnSucces(clasesRealIds[0], user);
                    break;
                }
                case 5: {
                    await _membresiaService.crearMembresia(clasesRealIds.ToArray(), fechaClaseInicial, user.Id);
                    // aca va lo de reservar mes siguiente
                    if (! await _membresiaService.reservarMesSiguiente(user.Id, clasesRealIds.First())){
                        return Unauthorized(new { message = "Solo se puede reservar 1 mes por delante del mes actual" });
                    }
                    break;
                }
                case 6:{
                    await _membresiaService.renovarMembresia(clasesRealIds.ToArray(), user.Id);
                    // aca va lo de reservar el siguiente mes
                    if (! await _membresiaService.reservarMesSiguiente(user.Id, clasesRealIds.First())){
                        return Unauthorized(new { message = "Solo se puede reservar 1 mes por delante del mes actual" });
                    }
                    break;
                }
            }

            return Ok();
        }


        // si por otro lado la operacion fue fail, tambien actualiza el estado para que el polling detenga el timer
        // y ejecuta la logica de fallo
        var isTerminalFailure = status is "rejected" or "cancelled";
        if (isTerminalFailure)
        {
            Console.WriteLine($"MP webhook detecto fallo terminal. status={status}, paymentId={paymentId}, preferenceId={preferenceId}");
            _pagarRestoPaymentService.UpdatePreferenceStatusFromWebhook(preferenceId, "failed");
            _pagarRestoPaymentService.UpdateUserPaymentStatusFromWebhook(user.Id, "failed");
            
            if (operation == 1)
            {
                await _pagarRestoPaymentService.OnFailAsync();
            }
            else if ((operation == 2 || operation == 3) && clasesRealIds.Count > 0)
            {
                await _pagarRestoPaymentService.OnFailSeniaAsync(clasesRealIds, user.Id);
            }
            else if (operation == 5){
                // obtengo el cronogramaId de la primer id de idClasesReales
                if(await _membresiaService.verificarMembresia(clasesRealIds.ToArray(), user.Id))
                {
                    return Unauthorized(new {message = "El usuario ya tiene la membresia"});
                }

                await _pagarRestoPaymentService.OnFailSeniaAsync(clasesRealIds, user.Id);
            }

            return Ok();
        }

        Console.WriteLine($"MP webhook sin estado terminal. status={status}, paymentId={paymentId}, preferenceId={preferenceId}");

        return Ok();
    }
}