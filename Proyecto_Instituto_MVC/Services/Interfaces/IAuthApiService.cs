using Proyecto_Instituto_MVC.DTOs.Auth;

namespace Proyecto_Instituto_MVC.Services.Interfaces;

public interface IAuthApiService
{
    Task<LoginApiResponse?> LoginAsync(LoginApiRequest request);
}
