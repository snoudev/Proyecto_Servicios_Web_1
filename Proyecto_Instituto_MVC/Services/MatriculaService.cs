using Proyecto_Instituto_MVC.DTOs.Matricula;
using System.Net;

namespace Proyecto_Instituto_MVC.Services;

public class MatriculaService(HttpClient httpClient)
{
    public async Task<List<MatriculaApiResponse>> ListarAsync(string? buscar = null)
    {
        var url = string.IsNullOrWhiteSpace(buscar)
            ? "api/Matricula"
            : $"api/Matricula?buscar={Uri.EscapeDataString(buscar.Trim())}";

        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<MatriculaApiResponse>>() ?? [];
    }

    public async Task<MatriculaApiResponse?> ObtenerPorIdAsync(int idMatricula)
    {
        var response = await httpClient.GetAsync($"api/Matricula/{idMatricula}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MatriculaApiResponse>();
    }

    public async Task<(bool Ok, string Mensaje, MatriculaApiResponse? Data)> ConfirmarAsync(ConfirmarMatriculaApiRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/Matricula", request);
        var contenido = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var error = string.IsNullOrWhiteSpace(contenido)
                ? "No se pudo confirmar la matrícula."
                : contenido.Trim('"');

            return (false, error, null);
        }

        var data = await response.Content.ReadFromJsonAsync<MatriculaApiResponse>();
        return (true, "Matrícula confirmada correctamente.", data);
    }
}
