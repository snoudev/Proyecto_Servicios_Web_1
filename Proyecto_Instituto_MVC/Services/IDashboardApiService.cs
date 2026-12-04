using Proyecto_Instituto_MVC.DTOs.Dashboard;

namespace Proyecto_Instituto_MVC.Services;

public interface IDashboardApiService
{
    Task<DashboardDto> ObtenerDashboardAsync(int limiteActividad = 10);
}