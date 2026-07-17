using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;
using Sportify.Server.Services;
using Sportify.Server.Dtos;

namespace Sportify.Server.Controllers;

[Authorize]
[ApiController]
[Route("turno")]
public class TurnoController : ControllerBase
{

    private readonly TurnoRepo _turnoRepo;
    private readonly ClaseRepo _claseRepo;
    private readonly UserManager<Usuario>  _userManager;
    private readonly EmailService _emailService;
    private readonly AvanzarListaService _avanzarListaService;
    private readonly PagarSeniaRepo _pagarSeniaRepo;
    private readonly AcreditadosRepo _acreditadosRepo;
    private readonly AnotadosRepo _anotadosRepo;
    private readonly MembresiaService _membresiaService;
    
    public TurnoController(MembresiaService membresiaService ,AnotadosRepo anotadosRepo, ClaseRepo claseRepo, TurnoRepo turnoRepo, EmailService emailService, UserManager<Usuario> userManager, AvanzarListaService avanzarListaService, PagarSeniaRepo pagarSeniaRepo, AcreditadosRepo acreditadosRepo)
    {
        _claseRepo = claseRepo;
        _turnoRepo = turnoRepo;
        _emailService = emailService;
        _userManager = userManager;
        _avanzarListaService = avanzarListaService;
        _pagarSeniaRepo = pagarSeniaRepo;
        _acreditadosRepo = acreditadosRepo;
        _anotadosRepo = anotadosRepo;
        _membresiaService = membresiaService;
    }
    // logica de membresia
    [HttpPost("iniciarReservaMembresia")]
    public async Task<IActionResult> iniciarReservaMembresia([FromBody] int[] idClasesReales)
    {
        try{
            Console.Write("trolaso2");
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }
            // llamo a ReservarTurno en TurnoRepo para todas las clases desde la semana a la que asistira hasta el fin de mes
            foreach (var idClaseReal in idClasesReales)
            {
                await _turnoRepo.ReservarCupoDuranteCompra(idClaseReal, user.Id);
            }
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }
    
    [HttpGet("hasCuposMembresia")]
    public async Task<IActionResult> hasCuposMembresia([FromQuery] String nombreActividad, [FromQuery] DateTime fechaClaseInicial)
    {
        try{
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }

            Console.WriteLine("fecha clase : Mes: " + fechaClaseInicial.Month + " dia: " + fechaClaseInicial.Day + " año: " + fechaClaseInicial.Year);

            int semana = 1; // 1 = semana de la clase ; 2 = semana siguiente pues la primera esta ocupada
            // chequeo que todas las clases de la semana actual tengan cupo 
            if (await _claseRepo.isSemanaActualOcupada(nombreActividad, fechaClaseInicial))
            {
                // si no, cheque que la semana siguiente hay cupo
                if (await _claseRepo.isSemanaSiguienteOcupada(nombreActividad, fechaClaseInicial))
                {
                    // si no, no se puede reservar la membresia
                    return BadRequest(new { message = "No es posible reservar la membresia debido a la falta de cupos" });   
                }    
                semana = 2;
            }
            return Ok(semana);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("getPrecioMembresia")]
    public async Task<IActionResult> getPrecioMembresia([FromQuery] int[] idClasesReales, [FromQuery] DateTime fechaClaseInicial, [FromQuery] int semanaInicial)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            if (semanaInicial == 2)
            {
                fechaClaseInicial = fechaClaseInicial.AddDays(7);
            }

            Console.WriteLine("fecha clase ini1111111111111111111cial: Mes: " + fechaClaseInicial.Month + " dia: " + fechaClaseInicial.Day + " año: " + fechaClaseInicial.Year);

            double precio;
            // chequeo si el user tiene penalizacion 
            if (await _acreditadosRepo.HasPenalizacion(user.Id))
            {
                // calculo precio para todo el mes
                precio = await _claseRepo.calcularPrecioMesCompleto(idClasesReales, fechaClaseInicial, user.Id);
            }
            else
            {
                // calculo precio desde la fecha de la clase inicial 
                precio = await _claseRepo.calcularPrecioDesdeFechaInicial(idClasesReales, fechaClaseInicial, user.Id);
            }
            return Ok(precio);
        }catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("isVencimientoMayorSigMes")]
    public async Task<IActionResult> isVencimientoMayorSigMes([FromQuery] DateTime vencimiento){
        return Ok(vencimiento.Month > DateTime.Today.AddMonths(1).Month);
    }

    [HttpGet("getPrecioMembresiaRenovada")]
    public async Task<IActionResult> getPrecioMembresiaRenovada([FromQuery] int[] idClasesReales)
    {
        try{
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }

            double precio;
            // chequeo si el user tiene penalizacion 
            if (await _acreditadosRepo.HasPenalizacion(user.Id))
            {
                // calculo precio para todo el mes
                precio = await _claseRepo.calcularPrecioMesCompletoRenovacion(idClasesReales);
            }
            else
            {
                // calculo precio desde la fecha actual 
                precio = await _claseRepo.calcularPrecioDesdeFechaActualRenovacion(idClasesReales);
            }
            return Ok(precio);
        }catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("failMembresia")]
    public async Task<IActionResult> OnFailMembresia([FromBody] int[] idClasesReales)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            // obtengo el cronogramaId de la primer id de idClasesReales
            if(await _membresiaService.verificarMembresia(idClasesReales, user.Id))
            {
                return Unauthorized(new {message = "El usuario ya tiene la membresia"});
            }
            
            await _pagarSeniaRepo.onPagoSeniaFail(idClasesReales.ToList(), user.Id);
            return Ok();
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpPost("successMembresia")]
    public async Task<IActionResult> OnSuccessMembresia([FromBody] MembresiaDto dto)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            Membresia mem = await _membresiaService.crearMembresia(dto.idClasesReales, dto.fechaClaseInicial, user.Id);

            // obtengo las clases reales
            List<ClaseReal> clasesReales = new List<ClaseReal>();
            foreach (int id in dto.idClasesReales){
                clasesReales.Add(await _claseRepo.GetClase(id));
            }

            // aca va lo de reservar el siguiente mes
            if (! await _membresiaService.reservarMesSiguiente(user.Id, dto.idClasesReales[0])){
                _emailService.MandarMensajeMembresiaComprada(user.Email, user.Nombre, user.Apellido, clasesReales, mem);
                return Ok(new { message = "Solo se puede reservar 1 mes por delante del mes actual" });
            }

            _emailService.MandarMensajeMembresiaComprada(user.Email, user.Nombre, user.Apellido, clasesReales, mem);

            return Ok();
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    }

    [HttpGet("getMembresias")]
    public async Task<IActionResult> getMembresia()
    {
        try{
            var user = await _userManager.GetUserAsync(User);        
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(await _turnoRepo.getMembresias(user.Id));
        }catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500, new { message = e.Message });
        }
    }

    // logica para renovar membresia, tendria que haber hecho un membresiaConttroller lpm
    [HttpPost("successMembresiaRenovada")]
    public async Task<IActionResult> OnSuccessMembresiaRenovada([FromBody] int[] idClasesReales)
    {
        try{
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }
            // obtengo la membresia
            Membresia mem = await _membresiaService.renovarMembresia(idClasesReales, user.Id);

            // obtengo las clases reales
            List<ClaseReal> clasesReales = new List<ClaseReal>();
            foreach (int id in idClasesReales){
                clasesReales.Add(await _claseRepo.GetClase(id));
            }

            // aca va lo de reservar el siguiente mes
            if (! await _membresiaService.reservarMesSiguiente(user.Id, idClasesReales[0])){
                _emailService.MandarMensajeMembresiaRenovada(user.Email, user.Nombre, user.Apellido, clasesReales,mem,false);
                return Ok(new { message = "Solo se puede reservar 1 mes por delante del mes actual" });
            }
            _emailService.MandarMensajeMembresiaRenovada(user.Email, user.Nombre, user.Apellido, clasesReales,mem,true);
            return Ok();
        }catch(Exception e)
        {
            return StatusCode(500, new { message = e.Message });
        }
    }
    ////
    
    [HttpPost("reservar/{idClaseReal}")]
    public async Task<IActionResult> ReservarCupoDuranteCompra([FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            // Verifico que la clase no sea mas de 7 dias
            if (await _claseRepo.IsClaseWeek(idClaseReal))
                return BadRequest("La clase aun no esta disponible para inscribirse");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que no haya reservado antes
            if (await _turnoRepo.IsUsuarioReservado(idClaseReal, user.Id))
                return BadRequest("Ya tienes una reserva para esta clase!");

            // Verifico que este libre para esa fecha
            if (await _turnoRepo.IsUsuarioOcupado(idClaseReal, user.Id))
                return BadRequest("Ya estas anotado en otra clase para la misma fecha!");
            
            // Verifico que no tenga cupon
            if (await _acreditadosRepo.HasUsuarioCupon(user.Id))
                return BadRequest("Tienes un cupon para utilizar!");
            
            // Si no se incremento el cupo (significa que hay ya maximo inscriptos) entonces debe de anotarse a la lista de espera, no reservar turno
            if (!await _turnoRepo.ReservarCupoDuranteCompra(idClaseReal, user.Id))
                return BadRequest("La clase ya se encuentra llena");
            
            return Created();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    [HttpPost("reservar-cupon/{idClaseReal}")]
    public async Task<IActionResult> ComprarConCupon([FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que no haya reservado antes
            if (await _turnoRepo.IsUsuarioReservado(idClaseReal, user.Id))
                return BadRequest("Ya tienes una reserva para esta clase!");
            
            // Verifico que este libre para esa fecha
            if (await _turnoRepo.IsUsuarioOcupado(idClaseReal, user.Id))
                return BadRequest("Ya estas anotado en otra clase para la misma fecha!");
            
            // Verifico que tenga cupon
            if (!await _acreditadosRepo.HasUsuarioCupon(user.Id))
                return BadRequest("No tienes ningun cupon!");
            
            // Verifico si se utiliza el cupon para confirmaar la lista de espera
            if (await _turnoRepo.IsUsuarioEnlistado(idClaseReal, user.Id))
            {
                // Si esta primero entonces nada mas seteo el cupon y mando el correo
                if (await _turnoRepo.IsNextUsuario(idClaseReal, user.Id))
                {
                    await _turnoRepo.SetEstadoCupon(idClaseReal, user.Id);
                    await _emailService.MandarMensajeTurnoConfirmadoConCupon(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            
                }
                else
                    // Si no retorno error
                    return BadRequest("No sos el siguiente en la posicion!");
            }
            // Si no se incremento el cupo (significa que hay ya maximo inscriptos) entonces debe de anotarse a la lista de espera, no reservar turno
            else
            {
                if (!await _turnoRepo.ReservarConCupon(idClaseReal, user.Id))
                    return BadRequest("La clase ya se encuentra llena");

                await _emailService.MandarMensajeTurnoReservadoConCupon(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            }
            
            return Created();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return StatusCode(500, ex.Message);
        }
    }
    
    [HttpPost("lista-espera/{idClaseReal}")]
    public async Task<IActionResult> AgregarListaEspera([FromRoute] int idClaseReal)
    {
        try
        {
            
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            Usuario user = await _userManager.GetUserAsync(HttpContext.User);
            
            // Verifico que no haya reservado antes
            if (await _turnoRepo.IsUsuarioReservado(idClaseReal, user.Id))
                return BadRequest("Ya tienes una reserva en esta clase!");
            
            // Verifico que no este enlistado
            if (await _turnoRepo.IsUsuarioEnlistado(idClaseReal, user.Id))
                return BadRequest("Ya estas en la lista de espera!");
            
            // Verifico que este libre para esa fecha
            if (await _turnoRepo.IsUsuarioOcupado(idClaseReal, user.Id))
                return BadRequest("Ya estas anotado en otra clase para la misma fecha!");
            
            // Verifico que este la maxima cantidad de inscriptos. Si hay cupos se retorna
            // Lo añado a la lista de espera
            if (!await _turnoRepo.EnlistarUsuario(idClaseReal, user.Id))
                return BadRequest("Clase con cupo disponible");
            
            // Mandamos el email
            _emailService.MandarMensajeEnlistarse(user.Email, user.Nombre, user.Apellido, await _turnoRepo.GetPosicionAbsolutaEspera(idClaseReal, user.Id), await _claseRepo.GetClase(idClaseReal));
            
            return Created();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpDelete("lista-espera/{idClaseReal}")]
    public async Task<IActionResult> SalirListaEspera([FromRoute] int idClaseReal)
    {
        try
        {
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que este en la lista de espera
            if (! await _turnoRepo.IsUsuarioEnlistado(idClaseReal, user.Id))
                return BadRequest("El usuario no se encuentra en la lista de espera");

            // Lo saco de la lista y me retorna el id del siguiente usuario en la lista para mandar el email
            int? idUsuario = await _turnoRepo.SalirLista(idClaseReal, user.Id);
            
            if (idUsuario != null)
                await _avanzarListaService.Execute((int) idUsuario, idClaseReal);
                
            // Mandamos el email
            _emailService.MandarMensajeDesenlistarse(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpDelete("cancelar/{idClaseReal}")]
    public async Task<IActionResult> CancelarTurno([FromRoute] int idClaseReal)
    {
        try
        {
            // Verifico que la id existe
            if (await _claseRepo.NotExisteClase(idClaseReal))
                return NotFound("No se encontro la clase");
            
            // Verifico que ya no haya ocurrido la clase
            if (await _claseRepo.VencioClase(idClaseReal))
                return BadRequest("Clase ya cerrada");
            
            // Verifico que este en los proximos 7 dias
            if (!await _claseRepo.CanCancel(idClaseReal))
                return BadRequest("Aun no puedes cancelar la clase!");
            
            Usuario user = await _userManager.GetUserAsync(User);
            
            // Verifico que este anotado en la clase
            if (! await _turnoRepo.IsUsuarioReservado(idClaseReal, user.Id))
                return BadRequest("El usuario no se encuentra anotado en la clase");
            
            // Cancela el turno, otorga cupon/penalizacion dependiendo de si fue antes de 48 horas y
            // Si hay usuarios en la lista de espera avanza, si no decremente los inscriptos.
            // Retorna el id del usuario siguiente en la lista de espera
            int? idUsuario = await _turnoRepo.CancelarTurno(idClaseReal, user);

            if (idUsuario != null)
                await _avanzarListaService.Execute((int) idUsuario, idClaseReal);
            
            // Mandamos el email
            _emailService.MandarMensajeTurnoCancelado(user.Email, user.Nombre, user.Apellido, await _claseRepo.GetClase(idClaseReal));
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpGet("cancelar/{idClaseReal}")]
    public async Task<IActionResult> GetConsecuencia([FromRoute] int idClaseReal){
        
        // Verifico que la id existe
        if (await _claseRepo.NotExisteClase(idClaseReal))
            return NotFound("No se encontro la clase");
            
        // Verifico que ya no haya ocurrido la clase
        if (await _claseRepo.VencioClase(idClaseReal))
            return BadRequest("Clase ya cerrada");
        
        Usuario user = await _userManager.GetUserAsync(User);
            
        if ( ! await _claseRepo.IsWithin48Hours(idClaseReal))
        {

            if (await _acreditadosRepo.HaveMembresiaVigente(user.Id, await _claseRepo.GetCronogramaId(idClaseReal)))
                return Ok("¡Recibiras un cupón!");
        }
        else
            return Ok("¡Recibiras una penalización!");

        return Ok("");
    }
    
    [HttpGet("proximos")]
    public async Task<IActionResult> GetProximos()
    {
        try
        {
            var id = await _userManager.GetUserAsync(User);
            return Ok(await _turnoRepo.GetProximosTurnos(id.Id));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return StatusCode(500, e.Message);
        }
    }
    
}