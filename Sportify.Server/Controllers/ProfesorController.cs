using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Models;
using Sportify.Server.Repositories;

namespace Sportify.Server.Controllers;
[ApiController]
[Route("[controller]")]
public class ProfesorController : ControllerBase
{
    private readonly UsuarioRepo _profesorRepo;

    public ProfesorController(UsuarioRepo profesorRepo)
    {
        _profesorRepo = profesorRepo;
    }
    [HttpGet("profesores")]
    public ActionResult<List<Usuario>> GetProfesores()
    {
        try {
        var profesores = _profesorRepo.GetProfesores();
        if (profesores == null)
        {
            return NotFound(new { mensaje = "No se encontraron profesores." });
        }
        return Ok(profesores);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest(new {mensaje = ex.Message});
        }
    }
}