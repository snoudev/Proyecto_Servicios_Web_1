using Proyecto_Instituto_MVC.DTOs.Alumno;
using Proyecto_Instituto_MVC.DTOs.Catalogo;

namespace Proyecto_Instituto_MVC.Services;

public class AlumnoService(HttpClient httpClient)
{
    private const string BaseRoute = "api/alumnos";

    public async Task<List<AlumnoApiResponse>> ListarAsync(string? buscar = null, bool? estado = null)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(buscar))
            queryParams.Add($"buscar={Uri.EscapeDataString(buscar.Trim())}");

        if (estado.HasValue)
            queryParams.Add($"estado={estado.Value.ToString().ToLower()}");

        var url = queryParams.Count > 0
            ? $"{BaseRoute}?{string.Join("&", queryParams)}"
            : BaseRoute;

        var data = await httpClient.GetFromJsonAsync<List<AlumnoApiResponse>>(url);

        return data ?? [];
    }

    public async Task<AlumnoApiResponse?> ObtenerPorIdAsync(int idAlumno)
    {
        var response = await httpClient.GetAsync($"{BaseRoute}/{idAlumno}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<AlumnoApiResponse>();
    }

    public async Task<(bool Ok, string Mensaje)> CrearAsync(AlumnoApiRequests.CrearAlumnoApiRequest request)
    {
        var response = await httpClient.PostAsJsonAsync(BaseRoute, request);

        if (response.IsSuccessStatusCode)
            return (true, "Alumno registrado correctamente.");

        var mensaje = await LeerMensajeErrorAsync(response, "No se pudo registrar el alumno.");

        return (false, mensaje);
    }

    public async Task<(bool Ok, string Mensaje)> ActualizarAsync(AlumnoApiRequests.ActualizarAlumnoApiRequest request)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"{BaseRoute}/{request.IdAlumno}",
            request
        );

        if (response.IsSuccessStatusCode)
            return (true, "Datos del alumno actualizados correctamente.");

        var mensaje = await LeerMensajeErrorAsync(response, "No se pudo actualizar el alumno.");

        return (false, mensaje);
    }

    public async Task<(bool Ok, string Mensaje)> CambiarEstadoAsync(int idAlumno, bool estado)
    {
        var request = new AlumnoApiRequests.CambiarEstadoAlumnoApiRequest
        {
            IdAlumno = idAlumno,
            Estado = estado
        };

        var response = await httpClient.PatchAsJsonAsync(
            $"{BaseRoute}/{idAlumno}/estado",
            request
        );

        if (response.IsSuccessStatusCode)
        {
            var accion = estado ? "activado" : "desactivado";

            return (true, $"Alumno {accion} correctamente.");
        }

        var mensaje = await LeerMensajeErrorAsync(
            response,
            "No se pudo cambiar el estado del alumno."
        );

        return (false, mensaje);
    }

    public async Task<List<CatalogoItemApiResponse>> ListarTiposDocumentoAsync()
    {
        var data = await httpClient.GetFromJsonAsync<List<CatalogoItemApiResponse>>(
            "api/catalogos/tipos-documento"
        );

        return data ?? [];
    }

    private static async Task<string> LeerMensajeErrorAsync(HttpResponseMessage response, string mensajePredeterminado)
    {
        var mensaje = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(mensaje))
            return mensaje.Trim('"');

        return mensajePredeterminado;
    }
}