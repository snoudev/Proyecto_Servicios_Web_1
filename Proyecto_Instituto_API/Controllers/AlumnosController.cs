
using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Alumno;
using Proyecto_Instituto_API.Services;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnosController(AlumnoService alumnoService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AlumnoResponse>>> Listar(string? buscar = null, bool? estado = null)
    {
        var lista = await alumnoService.ListarAsync(buscar, estado);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlumnoResponse>> ObtenerPorId(int id)
    {
        var alumno = await alumnoService.ObtenerPorIdAsync(id);

        if (alumno is null)
            return NotFound("No se encontró el alumno indicado.");

        return Ok(alumno);
    }

    [HttpPost]
    public async Task<ActionResult<AlumnoResponse>> Crear(CrearAlumnoRequest request)
    {
        try
        {
            var alumno = await alumnoService.CrearAsync(request);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = alumno.IdAlumno },
                alumno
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

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarAlumnoRequest request)
    {
        if (id != request.IdAlumno)
            return BadRequest("El ID de la URL no coincide con el del formulario.");

        try
        {
            var actualizado = await alumnoService.ActualizarAsync(request);

            if (!actualizado)
                return NotFound("No se encontró el alumno indicado.");

            return Ok("Datos del alumno actualizados correctamente.");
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

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, CambiarEstadoAlumnoRequest request)
    {
        if (id != request.IdAlumno)
            return BadRequest("El ID de la URL no coincide con el enviado.");

        var actualizado = await alumnoService.CambiarEstadoAsync(id, request.Estado);

        if (!actualizado)
            return NotFound("No se encontró el alumno indicado.");

        return Ok("Estado del alumno actualizado correctamente.");
    }
}
