using ApiEtudiants.Exceptions;
using ApiEtudiants.Models;
using ApiEtudiants.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiEtudiants.Controllers;

[ApiController]
[Route("filieres")]
public class FilieresController(FiliereService service) : ControllerBase
{
    // GET /filieres
    [HttpGet]
    public ActionResult<IReadOnlyList<Filiere>> Lister() => Ok(service.Lister());

    // GET /filieres/1
    [HttpGet("{id:int}")]
    public ActionResult<Filiere> Trouver(int id)
    {
        try
        {
            return Ok(service.Trouver(id));
        }
        catch (RessourceIntrouvableException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

    // GET /filieres/code/gl
    [HttpGet("code/{code}")]
    public ActionResult<Filiere> TrouverParCode(string code)
    {
        try
        {
            return Ok(service.TrouverParCode(code));
        }
        catch (RessourceIntrouvableException e)
        {
            return NotFound(new { message = e.Message });
        }
    }
}
