using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class Tarjeta
{
    public int Id { get; set; }
    public string NroTarjeta { get; set; } = "";
    public string Cvv { get; set; } = "";

    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }

    public double MontoDisponible { get; set; }
}