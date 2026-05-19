using Sportify.Server.Context;

namespace Sportify.Server.Repositories;

public class ListaEsperaRepo
{
    private readonly SportifyDB _context;

    public ListaEsperaRepo(SportifyDB context)
    {
        _context = context;
    }
    
}