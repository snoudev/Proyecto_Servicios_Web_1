using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Dashboard;
using Proyecto_Instituto_API.Services.Interfaces;

namespace Proyecto_Instituto_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard([FromQuery] int limiteActividad = 10)
    {
        if (limiteActividad <= 0)
            limiteActividad = 10;

        if (limiteActividad > 50)
            limiteActividad = 50;

        var data = await dashboardService.ObtenerDashboardAsync(limiteActividad);
        return Ok(data);
    }
}