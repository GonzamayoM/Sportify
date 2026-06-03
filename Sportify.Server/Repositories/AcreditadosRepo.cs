using Sportify.Server.Context;
using Sportify.Server.Models;
using Sportify.Server.Enums;

namespace Sportify.Server.Repositories;

public class AcreditadosRepo
{
    private readonly SportifyDB _context;

    public AcreditadosRepo(SportifyDB context)
    {
        _context = context;
    }

    public void agregarAcreditado(Acreditacion acreditacion)
    {
        _context.Acreditaciones.Add(acreditacion); // Recibo la acreditacion y la agrego a la base de datos.
        _context.SaveChanges();
    }
}