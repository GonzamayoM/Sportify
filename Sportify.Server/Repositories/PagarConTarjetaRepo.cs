using System;
using Sportify.Server.Context;

namespace Sportify.Server.Repositories;

public class PagarConTarjetaRepo
{
    private readonly SportifyDB _context;

    public PagarConTarjetaRepo(SportifyDB context)
    {
        _context = context;
    }

    public int GetIdTarjeta(PagoTarjetaDto dto)
    {
        int id = _context.Tarjetas.Where(t => t.NroTarjeta == dto.CardNumber &&
                                        t.Cvv == dto.Cvv && 
                                        t.ExpMonth == dto.ExpMonth &&
                                        t.ExpYear == dto.ExpYear)
                                    .Select(t => t.Id)
                                    .FirstOrDefault();
        return id;
    }

    public double GetFondosTarjeta(int id)
    {
        double fondos = _context.Tarjetas.Where(t=>t.Id == id)
                                            .Select(t=>t.MontoDisponible)
                                            .FirstOrDefault();

        return fondos;
    }
    public DateTime GetExpDate(int id)
    {
        int month = _context.Tarjetas.Where(t=>t.Id == id).Select(t=>t.ExpMonth).FirstOrDefault();
        int year = _context.Tarjetas.Where(t=>t.Id == id).Select(t=>t.ExpYear).FirstOrDefault();

        return new DateTime(year, month, 1);
    }

    public void DescontarMonto(PagoTarjetaDto dto)
    {
        var tarjeta = _context.Tarjetas.FirstOrDefault(t =>
            t.NroTarjeta == dto.CardNumber &&
            t.Cvv == dto.Cvv &&
            t.ExpMonth == dto.ExpMonth &&
            t.ExpYear == dto.ExpYear);


        tarjeta!.MontoDisponible -= dto.Monto;
        _context.SaveChanges();
    }
}
