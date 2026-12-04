using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Alumnos;
using Proyecto_Instituto_API.Services.Interfaces;

namespace Proyecto_Instituto_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlumnosController(IAlumnoService alumnoService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AlumnoDto>>> Listar([FromQuery] string? buscar = null, [FromQuery] bool? estado = null)
    {
        var lista = await alumnoService.ListarAsync(buscar, estado);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlumnoDto>> ObtenerPorId(int id)
    {
        var alumno = await alumnoService.ObtenerPorIdAsync(id);
        if (alumno is null)
            return NotFound(new { mensaje = "No se encontró el alumno indicado." });

        return Ok(alumno);
    }

    [HttpPost]
    public async Task<ActionResult<AlumnoDto>> Crear([FromBody] CrearAlumnoDto dto)
    {
        var (ok, mensaje, data) = await alumnoService.CrearAsync(dto);
        if (!ok)
            return BadRequest(new { mensaje });

        return CreatedAtAction(nameof(ObtenerPorId), new { id = data!.IdAlumno }, data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarAlumnoDto dto)
    {
        if (id != dto.IdAlumno)
            return BadRequest(new { mensaje = "El ID de la URL no coincide con el del formulario." });

        var (ok, mensaje) = await alumnoService.ActualizarAsync(dto);
        if (!ok)
            return BadRequest(new { mensaje });

        return Ok(new { mensaje });
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoAlumnoDto dto)
    {
        if (id != dto.IdAlumno)
            return BadRequest(new { mensaje = "El ID de la URL no coincide con el enviado." });

        var (ok, mensaje) = await alumnoService.CambiarEstadoAsync(id, dto.Estado);
        if (!ok)
            return BadRequest(new { mensaje });

        return Ok(new { mensaje });
    }
}