using Proyecto_Instituto_API.DTOs.Dashboard;

namespace Proyecto_Instituto_API.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> ObtenerDashboardAsync(int limiteActividad = 10);
}