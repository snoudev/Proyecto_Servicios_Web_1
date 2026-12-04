using Proyecto_Instituto_MVC.DTOs.Auth;
using Proyecto_Instituto_MVC.Services.Interfaces;

namespace Proyecto_Instituto_MVC.Services.Implementations;

public class AuthApiService(HttpClient httpClient) : IAuthApiService
{
    public async Task<LoginApiResponse?> LoginAsync(LoginApiRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/login",request);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<LoginApiResponse>();
    }
}
