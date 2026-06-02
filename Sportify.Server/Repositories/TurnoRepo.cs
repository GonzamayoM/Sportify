using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Dtos;
using Sportify.Server.Models;

namespace Sportify.Server.Repositories;

public class TurnoRepo
{
    private readonly SportifyDB _context;
    private readonly ClaseRepo _claseRepo;

    public TurnoRepo(SportifyDB context, ClaseRepo claseRepo)
    {
        _context = context;
        _claseRepo = claseRepo;
    }

    public async Task<bool> ReservarTurno(int idClaseReal, int idUsuario)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            
            int exito = await _context.ClaseReales
                .Where(c => c.Id == idClaseReal && c.Inscriptos < c.Cupo)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Inscriptos, c => c.Inscriptos + 1));

            if (exito == 0)
                return false;

            _context.Anotados.Add(new Anotado
            {
                Confirmado = true,
                Seniado = false,
                UsuarioId = idUsuario,
                ClaseRealId = idClaseReal
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }
            
    }

    public async Task<int> GetInscriptos(int idClaseReal)
    {
        return await _context.Anotados.CountAsync(a => a.ClaseRealId == idClaseReal && a.Confirmado == true);
    }

    public async Task<bool> IsUsuarioReservado(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado && a.Seniado);
    }
    
    public async Task<bool> IsUsuarioEnlistado(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado && !a.Seniado);
    }

    public async Task<bool> IsUsuarioInLista(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && a.Confirmado == false);
    }

    public async Task<bool> IsUsuarioOcupado(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados
            .AnyAsync(a=> 
                !a.Cancelado && 
                a.ClaseRealId != idClaseReal && 
                a.UsuarioId == idUsuario && 
                a.Clase.Fecha == _context.ClaseReales
                    .Where(c=> c.Id == idClaseReal)
                    .Select(c=>c.Fecha)
                    .FirstOrDefault()
                );
    }
    
    public async Task<bool> IsNextUsuario(int idClaseReal, int idUsuario)
    {
        int? pos = await _context.Anotados
            .Where(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado)
            .Select(a => a.Posicion).FirstOrDefaultAsync();

        return await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.SigListaPos == pos);
    }
    
    public async Task EnlistarUsuario(int idClaseReal, int idUsuario)
    {
        int pos = await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal).MaxAsync(a => a.Posicion) ?? 0;
        
        _context.Anotados.Add(new Anotado
        {
            Confirmado = false,
            Seniado = false,
            Posicion = pos +1,
            UsuarioId = idUsuario,
            ClaseRealId = idClaseReal
        });
        
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ConfirmarUsuario(int idClaseReal, int idUsuario)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            
            int exito = await _context.ClaseReales
                .Where(c => c.Id == idClaseReal && c.Inscriptos < c.Cupo)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Inscriptos, c => c.Inscriptos + 1));

            if (exito == 0)
                return false;
            
            await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.Confirmado, true));
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return true;
        }
        catch (Exception e)
        {
            transaction.Rollback();
            throw;
        }

    }

    public async Task SalirLista(int idClaseReal, int idUsuario)
    {

        // Creo una transaccion
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {

            // Si el usuario que quiere salir de la lista de espera, es el de la siguiente posicion entonces
            // se avanza en la lista al siguiente
            if (await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal
                                                      && a.UsuarioId == idUsuario
                                                      && a.Posicion == _context.ClaseReales
                                                          .Where(c => c.Id == idClaseReal)
                                                          .Select(c => c.SigListaPos)
                                                          .FirstOrDefault()))
                await this.AvanzarLista(idClaseReal);
            
            await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario)
                .ExecuteUpdateAsync(s=> s.SetProperty(a=> a.Cancelado, true)); 
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            transaction.Rollback();
            throw;
        }

    }

    // Llamado cuando se sale de la lista el usuario q estaba en la posicion siguiente y cuando se cancela el turno.
    // No se guarda en el metodo ya que depende respectivamente de cada transaccion
    public async Task AvanzarLista(int idClaseReal)
    {
        // Obtenemos la posicion actual
        int pos = await _claseRepo.GetPosicionSiguiente(idClaseReal);

        // Buscamos el siguiente en la lista de espera que no haya cancelado. Si no hay siguiente se mantiene el actual
        int sig = await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal && a.Posicion > pos && !a.Cancelado).Select(a => a.Posicion)
            .OrderBy(p => p).FirstOrDefaultAsync() ?? pos;

        // Seteamos la nueva posicion
        await _context.ClaseReales.Where(c => c.Id == idClaseReal)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.SigListaPos, sig));
    }

    public async Task<ProximaClaseDto[]> GetProximosTurnos(int idUsuario)
    {
        var cult = CultureInfo.GetCultureInfo("es-ES");
        
        return await _context.Anotados
            .Where(a => a.UsuarioId == idUsuario && a.Clase!.Fecha > DateTime.Now && !a.Cancelado)
            .OrderBy(a => a.Clase!.Fecha)
            .Select(a  => new ProximaClaseDto(a.Clase!.NombreActividad,
                a.Clase!.Fecha.ToString("ddd d MMM", cult),
                a.Clase!.Fecha.ToString("t", cult), a.Seniado,
                a.Seniado ? null : _context.Anotados
                    .Count(p=> p.ClaseRealId == a.ClaseRealId
                               && !p.Seniado
                               && !p.Cancelado
                               && p.Posicion >= _context.ClaseReales
                                   .Where(c=> c.Id == a.ClaseRealId)
                                   .Select(c => c.SigListaPos)
                                   .FirstOrDefault()
                               && p.Posicion <= a.Posicion)
                
                
                , a.Id,
                _context.ClaseReales.Any(c => c.Id == a.ClaseRealId && c.SigListaPos == a.Posicion),
                a.Clase.Id))
            .ToArrayAsync();
    }
    
    // Utilizado originalmente para GetProximosTurnos pero reemplazado por una consulta extensa debido a incompatibilidades. 
    public async Task<int?> GetPosicionAbsolutaEspera(int idClaseReal, int idUsuario)
    {
        int? posUsuario = await _context.Anotados.Where(a => a.UsuarioId == idUsuario && a.ClaseRealId == idClaseReal && !a.Seniado && !a.Cancelado)
            .Select(a => a.Posicion).FirstOrDefaultAsync();

        if (posUsuario == null)
            return null;
        
        int posAct = await _claseRepo.GetPosicionSiguiente(idClaseReal);
        return await _context.Anotados.CountAsync(a=> a.ClaseRealId == idClaseReal && !a.Seniado && !a.Cancelado && a.Posicion >= posAct && a.Posicion <= posUsuario);
    }
    
}