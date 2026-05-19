public class PagoTarjetaDto
{
    // monto va a ser calculado por la clase helperPago
    public double Monto { get; set; }
    //public int UserId { get; set; }
    //public List<int> IdsAPagar { get; set; } = new();

    // datos de tarjeta
    public string CardNumber { get; set; } = "";
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public string Cvv { get; set; } = "";

}