using Proyecto_Instituto_MVC.DTOs.Matricula;

namespace Proyecto_Instituto_MVC.Services;

public class PagoMatriculaService(HttpClient httpClient)
{
    public async Task<BuscarAlumnoPagoInicialApiResponse?> BuscarAlumnoPorDocumentoAsync(
    int idTipoDocumento,
    string documento)
    {
        var alumno = await BuscarAlumnoAsync(idTipoDocumento, documento);

        if (alumno is null)
            return null;

        var pagosPendientes = await ListarPendientesPorAlumnoAsync(alumno.IdAlumno);

        return new BuscarAlumnoPagoInicialApiResponse
        {
            Alumno = alumno,
            PagoPendiente = pagosPendientes.FirstOrDefault()
        };
    }

    private async Task<AlumnoPagoInicialApiResponse?> BuscarAlumnoAsync(
        int idTipoDocumento,
        string documento)
    {
        var response = await httpClient.GetAsync(
            $"api/PagoMatricula/buscar-alumno?idTipoDocumento={idTipoDocumento}&documento={Uri.EscapeDataString(documento)}"
        );

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AlumnoPagoInicialApiResponse>();
    }

    public async Task<PagoInicialApiResponse?> ObtenerPorIdAsync(int idPagoMatricula)
    {
        var response = await httpClient.GetAsync($"api/PagoMatricula/{idPagoMatricula}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PagoInicialApiResponse>();
    }

    public async Task<List<PagoInicialApiResponse>> ListarPendientesPorAlumnoAsync(int idAlumno)
    {
        var response = await httpClient.GetAsync(
            $"api/PagoMatricula/alumno/{idAlumno}/pendientes"
        );

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<PagoInicialApiResponse>>() ?? [];
    }

    public async Task<(bool Ok, string Mensaje, PagoInicialApiResponse? Data)> RegistrarAsync(
        RegistrarPagoInicialApiRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/PagoMatricula", request);
        var contenido = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var error = string.IsNullOrWhiteSpace(contenido)
                ? "No se pudo registrar el pago inicial."
                : contenido.Trim('"');

            return (false, error, null);
        }

        var data = await response.Content.ReadFromJsonAsync<PagoInicialApiResponse>();

        return (true, "Pago inicial registrado correctamente.", data);
    }
}
