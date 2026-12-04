using System.Net.Http.Json;
using Proyecto_Instituto_MVC.DTOs.Alumnos;

namespace Proyecto_Instituto_MVC.Services;

public class AlumnoService(HttpClient httpClient) : IAlumnoService
{
    private const string BaseRoute = "api/alumnos";

    public async Task<List<AlumnoDto>> ListarAsync(string? buscar = null, bool? estado = null)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(buscar))
            queryParams.Add($"buscar={Uri.EscapeDataString(buscar.Trim())}");

        if (estado.HasValue)
            queryParams.Add($"estado={estado.Value.ToString().ToLower()}");

        var url = queryParams.Count > 0
            ? $"{BaseRoute}?{string.Join("&", queryParams)}"
            : BaseRoute;

        var data = await httpClient.GetFromJsonAsync<List<AlumnoDto>>(url);
        return data ?? [];
    }

    public async Task<AlumnoDto?> ObtenerPorIdAsync(int idAlumno)
    {
        var response = await httpClient.GetAsync($"{BaseRoute}/{idAlumno}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<AlumnoDto>();
    }

    public async Task<(bool Ok, string Mensaje, AlumnoDto? Data)> CrearAsync(CrearAlumnoDto dto)
    {
        var response = await httpClient.PostAsJsonAsync(BaseRoute, dto);
        if (response.IsSuccessStatusCode)
        {
            var creado = await response.Content.ReadFromJsonAsync<AlumnoDto>();
            return (true, "Alumno registrado correctamente.", creado);
        }

        var mensajeError = await LeerMensajeErrorAsync(response, "No se pudo registrar el alumno.");
        return (false, mensajeError, null);
    }

    public async Task<(bool Ok, string Mensaje)> ActualizarAsync(ActualizarAlumnoDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"{BaseRoute}/{dto.IdAlumno}", dto);
        if (response.IsSuccessStatusCode)
            return (true, "Datos del alumno actualizados correctamente.");

        var mensajeError = await LeerMensajeErrorAsync(response, "No se pudo actualizar el alumno.");
        return (false, mensajeError);
    }

    public async Task<(bool Ok, string Mensaje)> CambiarEstadoAsync(int idAlumno, bool estado)
    {
        var payload = new { IdAlumno = idAlumno, Estado = estado };
        var response = await httpClient.PatchAsJsonAsync($"{BaseRoute}/{idAlumno}/estado", payload);

        if (response.IsSuccessStatusCode)
        {
            var accion = estado ? "activado" : "desactivado";
            return (true, $"Alumno {accion} correctamente.");
        }

        var mensajeError = await LeerMensajeErrorAsync(response, "No se pudo cambiar el estado del alumno.");
        return (false, mensajeError);
    }

    public async Task<List<TipoDocumentoDto>> ListarTiposDocumentoAsync()
    {
        // Si tu API aún no expone /api/tiposdocumento, devuelve lista vacía sin romper la vista
        var response = await httpClient.GetAsync("api/tiposdocumento");
        if (!response.IsSuccessStatusCode)
            return [];

        var data = await response.Content.ReadFromJsonAsync<List<TipoDocumentoDto>>();
        return data ?? [];
    }

    private static async Task<string> LeerMensajeErrorAsync(HttpResponseMessage response, string fallback)
    {
        try
        {
            var errorObj = await response.Content.ReadFromJsonAsync<ErrorApiResponse>();
            if (!string.IsNullOrWhiteSpace(errorObj?.Mensaje))
                return errorObj.Mensaje;
        }
        catch
        {
            // Ignora si el cuerpo no es JSON con propiedad "mensaje"
        }

        return fallback;
    }

    private sealed class ErrorApiResponse
    {
        public string? Mensaje { get; set; }
    }
}