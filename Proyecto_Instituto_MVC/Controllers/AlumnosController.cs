using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto_Instituto_MVC.DTOs.Alumnos;
using Proyecto_Instituto_MVC.Services;

namespace Proyecto_Instituto_MVC.Controllers;

public class AlumnosController : Controller
{
    private readonly IAlumnoService _alumnoService;

    public AlumnosController(IAlumnoService alumnoService)
    {
        _alumnoService = alumnoService;
    }

    // GET: /Alumnos?buscar=...&estado=...
    public async Task<IActionResult> Index(string? buscar = null, bool? estado = null)
    {
        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;

        var alumnos = await _alumnoService.ListarAsync(buscar, estado);
        return View(alumnos);
    }

    // GET: /Alumnos/Crear
    public async Task<IActionResult> Crear()
    {
        await CargarTiposDocumentoAsync();
        return View(new CrearAlumnoDto());
    }

    // POST: /Alumnos/Crear
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearAlumnoDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarTiposDocumentoAsync(dto.IdTipoDocumento);
            return View(dto);
        }

        var resultado = await _alumnoService.CrearAsync(dto);
        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarTiposDocumentoAsync(dto.IdTipoDocumento);
            return View(dto);
        }

        TempData["MensajeExito"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    // GET: /Alumnos/Editar/5
    public async Task<IActionResult> Editar(int id)
    {
        var alumno = await _alumnoService.ObtenerPorIdAsync(id);
        if (alumno is null)
        {
            return NotFound();
        }

        var dto = new ActualizarAlumnoDto
        {
            IdAlumno = alumno.IdAlumno,
            IdTipoDocumento = alumno.IdTipoDocumento,
            Documento = alumno.Documento,
            Nombres = alumno.Nombres,
            Apellidos = alumno.Apellidos,
            Telefono = alumno.Telefono,
            Correo = alumno.Correo,
            Estado = alumno.Estado
        };

        await CargarTiposDocumentoAsync(dto.IdTipoDocumento);
        return View(dto);
    }

    // POST: /Alumnos/Editar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ActualizarAlumnoDto dto)
    {
        if (id != dto.IdAlumno)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await CargarTiposDocumentoAsync(dto.IdTipoDocumento);
            return View(dto);
        }

        var resultado = await _alumnoService.ActualizarAsync(dto);
        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarTiposDocumentoAsync(dto.IdTipoDocumento);
            return View(dto);
        }

        TempData["MensajeExito"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    // POST: /Alumnos/CambiarEstado
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool estado)
    {
        var resultado = await _alumnoService.CambiarEstadoAsync(id, estado);
        TempData[resultado.Ok ? "MensajeExito" : "MensajeError"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarTiposDocumentoAsync(int? seleccionado = null)
    {
        var tipos = await _alumnoService.ListarTiposDocumentoAsync();
        ViewBag.TiposDocumento = new SelectList(tipos, "IdTipoDocumento", "Nombre", seleccionado);
    }
}