using Proyecto_Instituto_MVC.DTOs.Auth;

namespace Proyecto_Instituto_MVC.Services;

public class AuthApiService(HttpClient httpClient) 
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
