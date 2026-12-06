using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Matricula;
using Proyecto_Instituto_API.Services;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagoMatriculaController(PagoMatriculaService pagoMatriculaService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PagoInicialResponse>> ObtenerPorId(int id)
    {
        var pago = await pagoMatriculaService.ObtenerPorIdAsync(id);

        if (pago is null)
            return NotFound("No se encontró el pago de matrícula indicado.");

        return Ok(pago);
    }

    [HttpGet("alumno/{idAlumno:int}/pendientes")]
    public async Task<ActionResult<List<PagoInicialResponse>>> ListarPendientesPorAlumno(int idAlumno)
    {
        var lista = await pagoMatriculaService.ListarPendientesPorAlumnoAsync(idAlumno);
        return Ok(lista);
    }

    [HttpPost]
    public async Task<ActionResult<PagoInicialResponse>> Registrar(RegistrarPagoInicialRequest request)
    {
        try
        {
            var pago = await pagoMatriculaService.RegistrarAsync(request);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = pago.IdPagoMatricula },
                pago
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

    [HttpGet("buscar-alumno")]
    public async Task<ActionResult<AlumnoPagoInicialResponse>> BuscarAlumno(
    int idTipoDocumento,
    string documento)
    {
        var alumno = await pagoMatriculaService.BuscarAlumnoPorDocumentoAsync(
            idTipoDocumento,
            documento
        );

        if (alumno is null)
            return NotFound("No se encontró un alumno con el documento indicado.");

        return Ok(alumno);
    }
}