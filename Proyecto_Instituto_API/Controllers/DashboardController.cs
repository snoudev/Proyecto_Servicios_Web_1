
using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.Services;
using Proyecto_Instituto_API.DTOs.Dash;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(DashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetDashboard(int limiteActividad = 10)
    {
        if (limiteActividad <= 0)
            limiteActividad = 10;

        if (limiteActividad > 50)
            limiteActividad = 50;

        var data = await dashboardService.ObtenerDashboardAsync(limiteActividad);

        return Ok(data);
    }
}
