using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Controllers.DTOs;
using Microsoft.AspNetCore.Identity;
using Sportify.Server.Models;
namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class MercadoPagoController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly UserManager<Usuario> _userManager;

    public MercadoPagoController(IHttpClientFactory httpClientFactory, IConfiguration configuration, UserManager<Usuario> userManager)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _userManager = userManager;
    }

    [HttpPost("preference")]
    public async Task<IActionResult> CreatePreference([FromBody] CreateMercadoPagoPreferenceDto dto)
    {
        try{
            if (dto.Amount <= 0)
            {
                return BadRequest(new { message = "El monto debe ser mayor a cero." });
            }

            var accessToken = _configuration["MercadoPago:AccessToken"];
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return StatusCode(500, new { message = "Falta configurar MercadoPago:AccessToken en appsettings.json." });
            }

            var notificationUrl = _configuration["MercadoPago:NotificationUrl"];
            Console.WriteLine($"MP preference notification_url={notificationUrl}");

            // crea el cliente de forma segura 
            var client = _httpClientFactory.CreateClient();
            // añade autorizacion al cliente, usando el esquema Bearer y dandole nuestro accessToken
            // asi mercado pago puede autenticar el backend
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            var body = new
            {
                items = new[]
                {
                    new
                    {
                        title = dto.Title,
                        quantity = 1,
                        currency_id = dto.CurrencyId,
                        unit_price = dto.Amount,
                        description = dto.Description ?? dto.Title
                    }
                },
                external_reference = $"sportify-user-{user.Id}",
                metadata = new
                {
                    user_id = user.Id,
                    clase_real_ids = dto.ClaseRealIds,
                    operation = dto.Operation,
                    fechaClaseInicial = dto.fechaClaseInicial
                },
                notification_url = notificationUrl,
                // Forzar solo Wallet de Mercado Pago
                purpose = "wallet_purchase",

                // (opcional) excluye los tipos de pago indicados, con la linea de arriba deberia bastar, esto es por las dudas
                payment_methods = new
                {
                    excluded_payment_types = new[]
                    {
                        new { id = "credit_card" },
                        new { id = "debit_card" },
                        new { id = "ticket" },        // Rapipago/Pago Fácil
                        new { id = "bank_transfer" }, // transferencias (según país)
                        new { id = "atm" }
                    },
                    installments = 1 // max cuotas
                },
                // indica que solo hay dos flujos posibles en el pago: rechazado o aprobado (elimina in-process o pending por ej)
                binary_mode = true
            };

            using var response = await client.PostAsJsonAsync("https://api.mercadopago.com/checkout/preferences", body);
            JsonElement content;

            try
            {
                content = await response.Content.ReadFromJsonAsync<JsonElement>();
            }
            catch
            {
                content = default;
            }

            if (!response.IsSuccessStatusCode)
            {
                var message = content.ValueKind == JsonValueKind.Object && content.TryGetProperty("message", out var errorMessage)
                    ? errorMessage.GetString()
                    : "No se pudo crear la preferencia.";

                return StatusCode((int)response.StatusCode, new { message });
            }

            return Ok(new
            {
                preferenceId = content.GetProperty("id").GetString(),
                initPoint = content.ValueKind == JsonValueKind.Object && content.TryGetProperty("init_point", out var initPoint)
                    ? initPoint.GetString()
                    : null
            });
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    }
}
