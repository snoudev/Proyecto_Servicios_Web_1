using Proyecto_Instituto_MVC.DTOs.Dash;

namespace Proyecto_Instituto_MVC.Services;

public class DashboardService(HttpClient httpClient)
{
    public async Task<DashboardApiResponse> ObtenerDashboardAsync(int limiteActividad = 10)
    {
        var limite = limiteActividad <= 0 ? 10 : Math.Min(limiteActividad, 50);

        var data = await httpClient.GetFromJsonAsync<DashboardApiResponse>(
            $"api/dashboard?limiteActividad={limite}"
        );

        return data ?? new DashboardApiResponse();
    }
}