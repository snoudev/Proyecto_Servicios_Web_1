using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto_Instituto_MVC.DTOs.Alumno;
using Proyecto_Instituto_MVC.DTOs.Catalogo;
using Proyecto_Instituto_MVC.Services;

namespace Proyecto_Instituto_MVC.Controllers;

[Authorize]
public class AlumnosController(AlumnoService alumnoService) : Controller
{
    public async Task<IActionResult> Index(string? buscar = null, bool? estado = null)
    {
        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;

        var alumnos = await alumnoService.ListarAsync(buscar, estado);

        return View("Listar", alumnos);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarTiposDocumentoAsync();

        return View(new AlumnoApiRequests.CrearAlumnoApiRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(AlumnoApiRequests.CrearAlumnoApiRequest request)
    {
        if (!ModelState.IsValid)
        {
            await CargarTiposDocumentoAsync(request.IdTipoDocumento);
            return View(request);
        }

        var resultado = await alumnoService.CrearAsync(request);

        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);

            await CargarTiposDocumentoAsync(request.IdTipoDocumento);
            return View(request);
        }

        TempData["MensajeExito"] = resultado.Mensaje;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var alumno = await alumnoService.ObtenerPorIdAsync(id);

        if (alumno is null)
            return NotFound();

        var request = new AlumnoApiRequests.ActualizarAlumnoApiRequest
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

        await CargarTiposDocumentoAsync(request.IdTipoDocumento);

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, AlumnoApiRequests.ActualizarAlumnoApiRequest request)
    {
        if (id != request.IdAlumno)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await CargarTiposDocumentoAsync(request.IdTipoDocumento);
            return View(request);
        }

        var resultado = await alumnoService.ActualizarAsync(request);

        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);

            await CargarTiposDocumentoAsync(request.IdTipoDocumento);
            return View(request);
        }

        TempData["MensajeExito"] = resultado.Mensaje;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool estado)
    {
        Console.WriteLine($"ID recibido: {id}");
        Console.WriteLine($"Estado recibido por MVC: {estado}");

        var resultado = await alumnoService.CambiarEstadoAsync(id, estado);

        TempData[resultado.Ok ? "MensajeExito" : "MensajeError"] = resultado.Mensaje;

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarTiposDocumentoAsync(int? seleccionado = null)
    {
        var tipos = await alumnoService.ListarTiposDocumentoAsync();

        ViewBag.TiposDocumento = new SelectList(
            tipos,
            nameof(CatalogoItemApiResponse.Id),
            nameof(CatalogoItemApiResponse.Nombre),
            seleccionado
        );
    }
}