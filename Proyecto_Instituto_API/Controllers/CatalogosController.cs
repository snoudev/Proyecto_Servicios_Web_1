
using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Catalogo;
using Proyecto_Instituto_API.Services;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogosController(CatalogoService catalogoService) : ControllerBase
{
    [HttpGet("tipos-documento")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarTiposDocumento()
    {
        var tipos = await catalogoService.ListarTiposDocumentoAsync();

        return Ok(tipos);
    }

    [HttpGet("carreras")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarCarreras()
    {
        var carreras = await catalogoService.ListarCarrerasAsync();

        return Ok(carreras);
    }

    [HttpGet("ciclos")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarCiclos()
    {
        var ciclos = await catalogoService.ListarCiclosAsync();

        return Ok(ciclos);
    }

    [HttpGet("turnos")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarTurnos()
    {
        var turnos = await catalogoService.ListarTurnosAsync();

        return Ok(turnos);
    }

    [HttpGet("modalidades")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarModalidades()
    {
        var modalidades = await catalogoService.ListarModalidadesAsync();

        return Ok(modalidades);
    }

    [HttpGet("medios-pago")]
    public async Task<ActionResult<List<CatalogoItemResponse>>> ListarMediosPago()
    {
        var mediosPago = await catalogoService.ListarMediosPagoAsync();

        return Ok(mediosPago);
    }
}
