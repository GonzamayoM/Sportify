namespace Sportify.Server.Controllers.DTOs;

public class CreateMercadoPagoPreferenceDto
{
    public decimal Amount { get; set; }
    //public int UserId { get; set; }
    public List<int> ClaseRealIds { get; set; } = [];
    // 1 = pagar resto, 2 = pagar seña, etc.
    public int Operation { get; set; } = 1;
    public DateTime fechaClaseInicial { get; set; }
    public string Title { get; set; } = "Sportify";
    public string? Description { get; set; }
    public string CurrencyId { get; set; } = "ARS";
}
