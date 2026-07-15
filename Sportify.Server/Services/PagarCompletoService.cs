using Sportify.Server.Models;
using Sportify.Server.Repositories;

namespace Sportify.Server.Services;

public class PagarCompletoService {
    
    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly TurnoRepo _turnoRepo;
    private readonly EmailService _emailService;
    private readonly ClaseRepo _claseRepo;

    public PagarCompletoService(PagarSeniaRepo pagarSeniaRepo, TurnoRepo turnoRepo, EmailService emailService, ClaseRepo claseRepo) {
        _pagarSeniaRepo = pagarSeniaRepo;
        _turnoRepo = turnoRepo;
        _emailService = emailService;
        _claseRepo = claseRepo;
    }

    // Se deberia de hacer en una transaccion, pero meh:
    public async Task OnSucces(int idClaseReal, Usuario user) {
        
        // Si tiene recargo, se baja las penalizaciones y se pone el boolean de recargo en true
        if (await _pagarSeniaRepo.GetRecargo(user.Id))
        {
                    
            // En realidad, si tiene un recargo esto deberiaa ser tambien algo concurrente ya que si
            // compra dos clases al mismo tiempo, se le aplica el recargo a las dos, pero a 
            // estas alturas no importa
            await _pagarSeniaRepo.marcarRecargo(user.Id, idClaseReal);
            await _pagarSeniaRepo.reducirPenalizaciones(user.Id);
        }
                
        // Se cambia estado de comprando a completo
        await _turnoRepo.SetEstadoCompleto(idClaseReal, user.Id);
                
        await _emailService.MandarMensajeTurnoReservadoCompleto(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
    }
}