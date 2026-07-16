using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace Sportify.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class PagarSeniaHelperController : ControllerBase
{
    // me van a pasar el id de la clase real

    // imaginate que PagarRestoPaymentService se llama PagarPaymentService y es usado por senia y resto

    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly UserManager<Usuario> _userManager;
    private readonly PagarRestoPaymentService _pagarPaymentService;
    private readonly EmailService _emailService;
    private readonly AcreditadosRepo _acreditadosRepo;
    private const double recargoPorcentaje = 0.25;

    public PagarSeniaHelperController(PagarSeniaRepo pagarSeniaRepo, UserManager<Usuario> userManager, PagarRestoPaymentService pagarPaymentService, EmailService emailService, AcreditadosRepo acreditadosRepo)
    {
        _pagarSeniaRepo = pagarSeniaRepo;
        _userManager = userManager;
        _pagarPaymentService = pagarPaymentService;
        _emailService = emailService;
        _acreditadosRepo = acreditadosRepo;
    }

    // cuando el pago del senias se realize correctamente, se ejecuta este metodo
    // basicamente setea todos los bools "Seniado" en true
    [HttpPost("success")]
    public async Task<IActionResult> OnSuccess([FromBody] List<int> claseRealIds)
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            Console.WriteLine(claseRealIds.Count);
            await _pagarPaymentService.OnSuccessSeniaAsync(claseRealIds, user);

            //if (await _pagarSeniaRepo.GetRecargo(user.Id)){
              //  await _pagarSeniaRepo.marcarRecargo(user.Id);
                //await _pagarSeniaRepo.reducirPenalizaciones(user.Id);
            //}

            //// obtiene clases en base a la lista recivida 
            //List<ClaseReal> clases = await _pagarSeniaRepo.GetClases(claseRealIds);
            //// envia email
            //await _emailService.MandarMensajePagoSeniaCorrecto(user.Email, user.Nombre, user.Apellido, clases);
            return Ok();
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("failNormal")]
    public async Task<IActionResult> OnFailNormal([FromBody] List<int> claseRealIds)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            if (await _pagarSeniaRepo.isAlreadyPayed(claseRealIds, user.Id))
            {
                return Unauthorized(new {message = "Las clases ya estan pagadas"});
            }

            
            await _pagarPaymentService.OnFailSeniaAsync(claseRealIds, user.Id);
            return Ok();
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    
    }
    [HttpGet("tieneCupon")]
    public async Task<IActionResult> hasCupon()
    {
         try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            if (await _acreditadosRepo.HasUsuarioCupon(user.Id))
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
         }
        catch(Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }


    [HttpGet("recargo")]
    public async Task<IActionResult> hasRecargo()
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }
            return Ok(await _pagarSeniaRepo.GetRecargo(user.Id));
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    [HttpGet("precio")]
    public async Task<IActionResult> getPrecioAPagar([FromQuery] int[] claseRealIds)
    {
        try {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }
            
            double precio = _pagarSeniaRepo.GetPrecioClases(claseRealIds);

            if (precio <= 0)
                return NotFound();

            precio = precio/2;
            // no existen los descuentos no? al menos no estan en la base de datos
            //bool descuento = _pagarRestoRepo.GetDescuento();

            // obtiene si el usuario tiene recargo o no 
            if ( await _pagarSeniaRepo.GetRecargo(user.Id)) precio += precio * recargoPorcentaje;

            return Ok(precio);
        } catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    
    // Si ponemos authorize sacmos el error de notfound
    [HttpGet("cupon")]
    public async Task<IActionResult> HasCupon()
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
        
            return user == null ? NotFound("El usuario no existe en el sistema") : Ok(await _acreditadosRepo.HasUsuarioCupon(user.Id));
        }
        catch (Exception e)
        {
            Console.WriteLine("Error de Get Cupon: " + e.Message);
            return StatusCode(500, e.Message);
        }
    }
      
    // Si ponemos authorize sacmos el error de notfound
    [HttpGet("haveMembresia/{idClaseCronograma}")]
    public async Task<IActionResult> HaveMembresiaVigente([FromRoute] int idClaseCronograma)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
        
            return user == null ? NotFound("El usuario no existe en el sistema") : Ok(await _acreditadosRepo.HaveMembresiaVigente(user.Id, idClaseCronograma));
        }
        catch (Exception e)
        {
            Console.WriteLine("Error de Have Membresia Vigente: " + e.Message);
            return StatusCode(500, e.Message);
        }
    }
}