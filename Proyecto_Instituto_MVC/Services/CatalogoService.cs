using Proyecto_Instituto_MVC.DTOs.Catalogo;

namespace Proyecto_Instituto_MVC.Services;

public class CatalogoService(HttpClient httpClient)
{
    public Task<List<CatalogoItemApiResponse>> ListarTiposDocumentoAsync() =>
        ObtenerListaAsync("api/Catalogos/tipos-documento");

    public Task<List<CatalogoItemApiResponse>> ListarCarrerasAsync() =>
        ObtenerListaAsync("api/Catalogos/carreras");

    public Task<List<CatalogoItemApiResponse>> ListarCiclosAsync() =>
        ObtenerListaAsync("api/Catalogos/ciclos");

    public Task<List<CatalogoItemApiResponse>> ListarTurnosAsync() =>
        ObtenerListaAsync("api/Catalogos/turnos");

    public Task<List<CatalogoItemApiResponse>> ListarModalidadesAsync() =>
        ObtenerListaAsync("api/Catalogos/modalidades");

    public Task<List<CatalogoItemApiResponse>> ListarMediosPagoAsync() =>
        ObtenerListaAsync("api/Catalogos/medios-pago");

    private async Task<List<CatalogoItemApiResponse>> ObtenerListaAsync(string ruta)
    {
        var response = await httpClient.GetAsync(ruta);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<CatalogoItemApiResponse>>() ?? [];
    }
}
