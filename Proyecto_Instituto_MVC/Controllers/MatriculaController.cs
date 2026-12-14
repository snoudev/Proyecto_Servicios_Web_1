using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_MVC.DTOs.Matricula;
using Proyecto_Instituto_MVC.Services;
using System.Security.Claims;

namespace Proyecto_Instituto_MVC.Controllers;

[Authorize]
public class MatriculaController(
    MatriculaService matriculaService,
    CatalogoService catalogoService,
    AlumnoService alumnoService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? buscar = null)
    {
        var lista = await matriculaService.ListarAsync(buscar);
        ViewBag.Buscar = buscar;
        return View(lista);
    }

    [HttpGet]
    public async Task<IActionResult> Confirmar(int idAlumno, int idPagoMatricula)
    {
        if (idAlumno <= 0 || idPagoMatricula <= 0)
        {
            TempData["Error"] = "Primero debe buscar un alumno y seleccionar un pago inicial.";
            return RedirectToAction("Registrar", "PagoMatricula");
        }

        if (!await CargarDatosConfirmacionAsync(idAlumno))
        {
            TempData["Error"] = "No se encontró el alumno indicado.";
            return RedirectToAction("Registrar", "PagoMatricula");
        }

        var model = new ConfirmarMatriculaApiRequest
        {
            IdAlumno = idAlumno,
            IdPagoMatricula = idPagoMatricula
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(ConfirmarMatriculaApiRequest request)
    {
        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuarioClaim, out var idUsuario))
            request.IdUsuario = idUsuario;

        if (request.IdAlumno <= 0 || request.IdPagoMatricula <= 0 ||
            request.IdCarrera <= 0 || request.IdTurno <= 0 || request.IdModalidad <= 0)
        {
            TempData["Error"] = "Complete el alumno, pago inicial, carrera, turno y modalidad.";

            if (!await CargarDatosConfirmacionAsync(request.IdAlumno))
                return RedirectToAction("Registrar", "PagoMatricula");

            return View(request);
        }

        if (request.IdUsuario <= 0)
        {
            TempData["Error"] = "No se pudo identificar al usuario de la sesión.";

            if (!await CargarDatosConfirmacionAsync(request.IdAlumno))
                return RedirectToAction("Registrar", "PagoMatricula");

            return View(request);
        }

        var resultado = await matriculaService.ConfirmarAsync(request);

        if (!resultado.Ok || resultado.Data is null)
        {
            TempData["Error"] = resultado.Mensaje;

            if (!await CargarDatosConfirmacionAsync(request.IdAlumno))
                return RedirectToAction("Registrar", "PagoMatricula");

            return View(request);
        }

        TempData["Success"] = resultado.Mensaje;
        return RedirectToAction(nameof(Boleta), new { id = resultado.Data.IdMatricula });
    }

    [HttpGet]
    public async Task<IActionResult> Boleta(int id)
    {
        if (id <= 0)
        {
            TempData["Error"] = "Primero debe confirmar una matrícula para consultar su boleta.";
            return RedirectToAction("Registrar", "PagoMatricula");
        }

        var matricula = await matriculaService.ObtenerPorIdAsync(id);

        if (matricula is null)
        {
            TempData["Error"] = "No se encontró la matrícula indicada.";
            return RedirectToAction(nameof(Index));
        }

        return View(matricula);
    }

    private async Task CargarCatalogosAsync()
    {
        ViewBag.Carreras = await catalogoService.ListarCarrerasAsync();
        ViewBag.Turnos = await catalogoService.ListarTurnosAsync();
        ViewBag.Modalidades = await catalogoService.ListarModalidadesAsync();
    }

    private async Task<bool> CargarDatosConfirmacionAsync(int idAlumno)
    {
        var alumno = await alumnoService.ObtenerPorIdAsync(idAlumno);

        if (alumno is null)
            return false;

        ViewBag.Alumno = alumno;

        await CargarCatalogosAsync();

        return true;
    }
}