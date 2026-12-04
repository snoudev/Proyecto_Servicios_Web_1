using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_MVC.Services;

namespace Proyecto_Instituto_MVC.Controllers;

public class DashboardController(IDashboardApiService dashboardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int limiteActividad = 10)
    {
        var modelo = await dashboardService.ObtenerDashboardAsync(limiteActividad);
        return View(modelo);
    }
}