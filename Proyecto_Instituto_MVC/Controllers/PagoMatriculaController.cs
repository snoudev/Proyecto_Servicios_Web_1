using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_MVC.DTOs.Matricula;
using Proyecto_Instituto_MVC.Services;
using System.Security.Claims;

namespace Proyecto_Instituto_MVC.Controllers;

[Authorize]
public class PagoMatriculaController(
    PagoMatriculaService pagoMatriculaService,
    CatalogoService catalogoService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Registrar()
    {
        await CargarCatalogosAsync();

        return View(new RegistrarPagoInicialApiRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(RegistrarPagoInicialApiRequest request)
    {
        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario <= 0)
        {
            TempData["Error"] = "No se pudo identificar al usuario de la sesión.";
            await CargarCatalogosAsync();
            return View(request);
        }

        request.IdUsuario = idUsuario;

        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync();
            return View(request);
        }

        var resultado = await pagoMatriculaService.RegistrarAsync(request);

        if (!resultado.Ok || resultado.Data is null)
        {
            TempData["Error"] = resultado.Mensaje;
            await CargarCatalogosAsync();
            return View(request);
        }

        TempData["Success"] = resultado.Mensaje;

        return RedirectToAction("Confirmar", "Matricula", new
        {
            idAlumno = resultado.Data.IdAlumno,
            idPagoMatricula = resultado.Data.IdPagoMatricula
        });
    }

    [HttpGet]
    public async Task<IActionResult> BuscarAlumno(int idTipoDocumento, string documento)
    {
        if (idTipoDocumento <= 0 || string.IsNullOrWhiteSpace(documento))
            return BadRequest("Ingrese un tipo y número de documento válidos.");

        var resultado = await pagoMatriculaService.BuscarAlumnoPorDocumentoAsync(
            idTipoDocumento,
            documento.Trim()
        );

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }

    private async Task CargarCatalogosAsync()
    {
        ViewBag.TiposDocumento = await catalogoService.ListarTiposDocumentoAsync();
        ViewBag.MediosPago = await catalogoService.ListarMediosPagoAsync();
    }
}
