using Microsoft.AspNetCore.Mvc;
using Sportify.Server.Repository;
using Sportify.Server.Models;
namespace Sportify.Server.Controllers;
[ApiController]
[Route("[controller]")]
public class ProfesorController
{
    private readonly ProfesorRepo _profesorRepo;

    public ProfesorController(IProfesorRepo profesorRepo)
    {
        _profesorRepo = profesorRepo;
    }
    [HttpGet("profesores")]
    public List<Profesor> GetProfesores()
    {
        return _profesorRepo.GetProfesores();
    }
}