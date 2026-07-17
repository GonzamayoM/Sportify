using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Dtos;
using Sportify.Server.Enums;
using Sportify.Server.Models;

namespace Sportify.Server.Repositories;

public class TurnoRepo
{
    private readonly SportifyDB _context;
    private readonly ClaseRepo _claseRepo;
    private readonly AcreditadosRepo _acreditadosRepo;

    public TurnoRepo(SportifyDB context, ClaseRepo claseRepo, AcreditadosRepo acreditadosRepo)
    {
        _context = context;
        _claseRepo = claseRepo;
        _acreditadosRepo = acreditadosRepo;
    }

    // getMembresias para cuando hay que renovar
    public async Task<List<Membresia>> getMembresias(int userId)
    {
        return await _context.Membresias.Where(m=>m.UsuarioId == userId &&
                                        (m.Vencimiento > DateTime.Today || m.Vencimiento.Month == DateTime.Today.Month))
                                    .Include(m=>m.ClaseCronograma)
                                    .ToListAsync();
    }
    // getMembresias para cuando hay que reservar clasesReales al inicio del mes
    public List<Membresia> getMembresias()
    {
        return  _context.Membresias.Where(m=>m.Vencimiento > DateTime.Today)
                                    .Include(m=>m.ClaseCronograma)
                                    .ToList();
    }

    // metodo que para nada fue descaradamente copiado del metodo ReservarCupoDuranteCompra
    public void reservarClasesMembresia(int userId, int idClaseReal)
    {
        using var transaction = _context.Database.BeginTransaction();

        try
        {
            _context.Database.ExecuteSqlRaw(
                "SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            // mantengo el chequeo de cupos pero igual DEBERIA ser IMPOSIBLE que no haya cupos al momento de reservar
            int exito = _context.ClaseReales
                .Where(c => c.Id == idClaseReal && c.Inscriptos < c.Cupo)
                .ExecuteUpdate(s => s.SetProperty(c => c.Inscriptos, c => c.Inscriptos + 1));

            if (exito == 0)
            {
                transaction.Commit();
                return;
            }

            _context.Anotados.Add(new Anotado
            {
                EstadoInscripcion = EstadoInscripcion.reservado,
                UsuarioId = userId,
                ClaseRealId = idClaseReal
            });

            _context.SaveChanges();
            transaction.Commit();
            return;
        }
        catch (Exception e)
        {
            transaction.Rollback();
            throw;
        }
    }

    // Reserva el cupo de la clase, si es que hay, y añade la fila en anotados en estado "comprando".
    // Utilizado unicamente por la compra de seña/completo de clase.
    public async Task<bool> ReservarCupoDuranteCompra(int idClaseReal, int idUsuario)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                // yo cuando quiero ser unico y diferente: 
                "SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            
            int exito = await _context.ClaseReales
                .Where(c => c.Id == idClaseReal && c.Inscriptos < c.Cupo)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Inscriptos, c => c.Inscriptos + 1));

            if (exito == 0)
            {
                await transaction.CommitAsync();
                return false;
            }

            _context.Anotados.Add(new Anotado
            {
                EstadoInscripcion = EstadoInscripcion.comprando,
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
    
    // Reserva la clase directamente con el cupon
    public async Task<bool> ReservarConCupon(int idClaseReal, int idUsuario)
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
            {
                await transaction.CommitAsync();
                return false;
            }

            _context.Anotados.Add(new Anotado
            {
                EstadoInscripcion = EstadoInscripcion.cupon,
                UsuarioId = idUsuario,
                ClaseRealId = idClaseReal
            });
            
            await _acreditadosRepo.RemoveCupon(idUsuario);
                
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

    public async Task<int?> CancelarTurno(int idClaseReal, Usuario user)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _context.Database.ExecuteSqlRawAsync("SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            
            // Obtenemos el turno
            // El turno se puede cancelar desde si esta reservado como miembro, seniado, completo o con cupon. 
            Anotado turno = await _context.Anotados
                .Include(a => a.Clase)
                .FirstOrDefaultAsync(a => a.ClaseRealId == idClaseReal && a.EstadoInscripcion >= EstadoInscripcion.reservado && a.UsuarioId == user.Id && !a.Cancelado);

            turno.Cancelado = true;
            
            // Si cancela > 48 horas y la clase que cancela pertenece a una membresia vigente del usuario
            // se le otorga un cupon. Si cancela <= 48 se le da una penalizacion.
            if ( ! await _claseRepo.IsWithin48Hours(idClaseReal)) {
                
                if (await _acreditadosRepo.HaveMembresiaVigente(user.Id, turno.Clase.ClaseCronogramaId))
                    await _acreditadosRepo.AddCupon(user.Id);
            }
            else
                await _acreditadosRepo.AddPenalizacion(user.Id);
            
            
            
            // Si hay alguien en la lista de espera, mantenemos los inscriptos y avanzamos la lista
            // y retornamos al usuario para enviarle el email. Si no hay nadie en la lista de espera
            // disminuimos los inscriptos en 1
            int? idSiguiente = await this.AvanzarLista(idClaseReal);

            if (idSiguiente == null)
                await _claseRepo.DecrementarInscriptos(idClaseReal);
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return idSiguiente;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    
    public async Task<bool> IsUsuarioReservado(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado && a.EstadoInscripcion >= EstadoInscripcion.reservado);
    }
    
    public async Task<bool> IsUsuarioEnlistado(int idClaseReal, int idUsuario)
    {
        return await _context.Anotados.AnyAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado && a.EstadoInscripcion == EstadoInscripcion.enlistado);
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
            .Where(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado && a.EstadoInscripcion == EstadoInscripcion.enlistado)
            .Select(a => a.Posicion).FirstOrDefaultAsync();

        return await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.SigListaPos >= pos);
    }
    
    public async Task<bool> EnlistarUsuario(int idClaseReal, int idUsuario)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Bloqueamos la fila de la clase por si alguien justo cancela turno/sale de la lista de espera la primera posicion y necesita los inscriptos
            await _context.Database.ExecuteSqlRawAsync("SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE ", idClaseReal);

            // Si no existe la clase donde el cupo este lleno retorno
            if (!await _context.ClaseReales.AnyAsync(c => c.Id == idClaseReal && c.Inscriptos == c.Cupo))
            {
                await transaction.CommitAsync();
                return false;
            }
            
            // Obtengo la posicion maxima
            int pos = await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal).MaxAsync(a => a.Posicion) ?? 0;
        
            _context.Anotados.Add(new Anotado
            {
                EstadoInscripcion = EstadoInscripcion.enlistado,
                Posicion = pos +1,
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
    
    public async Task<int?> SalirLista(int idClaseReal, int idUsuario)
    {

        // Creo una transaccion
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Bloquea la fila de la clase por si justo llega un nuevo "enlistado"
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM ClaseReales WHERE Id = {0} FOR UPDATE",
                idClaseReal);
            
            // Obtenemos el anotado
            Anotado anotado = await _context.Anotados.FirstOrDefaultAsync(a => a.ClaseRealId == idClaseReal && a.UsuarioId == idUsuario && !a.Cancelado);

            int? idSiguiente = null;
            
            // Si el usuario que quiere salir de la lista de espera, es el de la siguiente posicion entonces
            if (anotado.Posicion <= await _context.ClaseReales
                    .Where(c => c.Id == idClaseReal)
                    .Select(c => c.SigListaPos)
                    .FirstOrDefaultAsync())
            {
                // Si existe algun otro usuario que este SI o SI adelante de él
                // Avanzamos en la lista, si no, liberamos el cupo
                if (await _context.Anotados.AnyAsync(a =>
                        a.ClaseRealId == idClaseReal &&
                        a.UsuarioId != idUsuario &&
                        a.Posicion > anotado.Posicion)
                   )
                    idSiguiente = await this.AvanzarLista(idClaseReal);
                else
                    await _claseRepo.DecrementarInscriptos(idClaseReal);
            }
            
            anotado.Cancelado = true;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return idSiguiente;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }

    }
    
    // Llamado cuando se sale de la lista el usuario q estaba en la posicion siguiente y cuando se cancela el turno.
    // No se guarda en el metodo ya que depende respectivamente de cada transaccion
    public async Task<int?> AvanzarLista(int idClaseReal)
    {
        // Obtenemos la posicion actual
        int pos = await _claseRepo.GetPosicionSiguiente(idClaseReal);
        
        // Buscamos el siguiente en la lista de espera que no haya cancelado. Si no hay siguiente se mantiene el actual
        AvanzarListaRepoDto? sig = await _context.Anotados.Where(a => a.ClaseRealId == idClaseReal && a.Posicion > pos && !a.Cancelado).OrderBy(p => p).Select(a => new AvanzarListaRepoDto(a.UsuarioId, a.Posicion)).FirstOrDefaultAsync();

        // Si avanzo la posicion (es decir q hay mas gente) Lo ponemos en confirmado al nuevo
        if (sig != null)
        {
            
            // Seteamos la nueva posicion
            await _context.ClaseReales.Where(c => c.Id == idClaseReal)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.SigListaPos, sig.Posicion));

            return sig.IdUsuario;
        }

        return null;
    }

    public async Task<ProximaClaseDto[]> GetProximosTurnos(int idUsuario)
    {
        var cult = CultureInfo.GetCultureInfo("es-ES");
        
        return await _context.Anotados
            .Where(a => a.UsuarioId == idUsuario &&
                        a.Clase!.Fecha > DateTime.Now &&
                        !a.Cancelado &&
                        a.EstadoInscripcion != EstadoInscripcion.comprando &&
                        a.EstadoInscripcion != EstadoInscripcion.reservado)
            .OrderBy(a => a.Clase!.Fecha)
            .Select(a  => new ProximaClaseDto(a.Clase!.NombreActividad,
                a.Clase!.Fecha.ToString("ddd d MMM", cult),
                a.Clase!.Fecha.ToString("t", cult), a.EstadoInscripcion == EstadoInscripcion.seniado,
                !(a.EstadoInscripcion == EstadoInscripcion.enlistado) ? null : _context.Anotados
                    .Count(p=> p.ClaseRealId == a.ClaseRealId
                               && p.EstadoInscripcion == EstadoInscripcion.enlistado
                               && !p.Cancelado
                               && p.Posicion >= _context.ClaseReales
                                   .Where(c=> c.Id == a.ClaseRealId)
                                   .Select(c => c.SigListaPos)
                                   .FirstOrDefault()
                               && p.Posicion <= a.Posicion)
                
                
                , a.Id,
                _context.ClaseReales.Any(c => c.Id == a.ClaseRealId && c.SigListaPos == a.Posicion),
                a.Clase.Id,
                a.Clase.Precio,
                a.Clase.Fecha > DateTime.Now.AddHours(167)))
            .ToArrayAsync();
    }
    
    // Utilizado originalmente para GetProximosTurnos pero reemplazado por una consulta extensa debido a incompatibilidades.
    // Se utiliza para mandar el email
    public async Task<int?> GetPosicionAbsolutaEspera(int idClaseReal, int idUsuario)
    {
        int? posUsuario = await _context.Anotados.Where(a => a.UsuarioId == idUsuario && a.ClaseRealId == idClaseReal && a.EstadoInscripcion == EstadoInscripcion.enlistado && !a.Cancelado)
            .Select(a => a.Posicion).FirstOrDefaultAsync();

        if (posUsuario == null)
            return null;
        
        int posAct = await _claseRepo.GetPosicionSiguiente(idClaseReal);
        return await _context.Anotados.CountAsync(a=> a.ClaseRealId == idClaseReal && a.EstadoInscripcion == EstadoInscripcion.enlistado && !a.Cancelado && a.Posicion >= posAct && a.Posicion <= posUsuario);
    }

    // Utilizado desde pagar completo y confirmar turno desde lista de espera normal
    public async Task SetEstadoCompleto(int idClaseReal, int idUsuario)
    {
        await _context.Anotados
            .Where(a => a.UsuarioId == idUsuario && a.ClaseRealId == idClaseReal && !a.Cancelado &&
                        (a.EstadoInscripcion == EstadoInscripcion.comprando || a.EstadoInscripcion == EstadoInscripcion.enlistado))
            .ExecuteUpdateAsync(s=> s
                .SetProperty(a=> a.EstadoInscripcion, EstadoInscripcion.completo));
    }
    
    // Utilizado unicamente si se compra la clase con cupon desde la lista de espera
    public async Task SetEstadoCupon(int idClaseReal, int idUsuario)
    {
        await _context.Anotados
            .Where(a => a.UsuarioId == idUsuario && a.ClaseRealId == idClaseReal && !a.Cancelado && a.EstadoInscripcion == EstadoInscripcion.enlistado)
            .ExecuteUpdateAsync(s=> s
                .SetProperty(a=> a.EstadoInscripcion, EstadoInscripcion.cupon));
    }
    public List<Anotado> TieneListadeespera(int id)
    {
        return _context.Anotados.Where(a => a.ClaseRealId == id && a.EstadoInscripcion == EstadoInscripcion.enlistado && !a.Cancelado).OrderBy( a => a.Posicion ).ToList();
    }

}