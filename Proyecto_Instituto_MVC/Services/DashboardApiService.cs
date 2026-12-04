using System.Net.Http.Json;
using Proyecto_Instituto_MVC.DTOs.Dashboard;

namespace Proyecto_Instituto_MVC.Services;

public class DashboardApiService(HttpClient httpClient) : IDashboardApiService
{
    public async Task<DashboardDto> ObtenerDashboardAsync(int limiteActividad = 10)
    {
        var limite = limiteActividad <= 0 ? 10 : Math.Min(limiteActividad, 50);
        var data = await httpClient.GetFromJsonAsync<DashboardDto>($"api/dashboard?limiteActividad={limite}");
        return data ?? new DashboardDto();
    }
}