using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Matricula;
using Proyecto_Instituto_API.Services;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatriculaController(MatriculaService matriculaService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MatriculaResponse>>> Listar(string? buscar = null)
    {
        var lista = await matriculaService.ListarAsync(buscar);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatriculaResponse>> ObtenerPorId(int id)
    {
        var matricula = await matriculaService.ObtenerPorIdAsync(id);

        if (matricula is null)
            return NotFound("No se encontró la matrícula indicada.");

        return Ok(matricula);
    }

    [HttpPost]
    public async Task<ActionResult<MatriculaResponse>> Confirmar(ConfirmarMatriculaRequest request)
    {
        try
        {
            var matricula = await matriculaService.ConfirmarAsync(request);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = matricula.IdMatricula },
                matricula
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
