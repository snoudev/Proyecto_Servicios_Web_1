using Proyecto_Instituto_API.DTOs.Auth;

namespace Proyecto_Instituto_API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> ValidarCredencialesAsync(LoginRequest request);
    }
}
