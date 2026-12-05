using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto_API.DTOs.Auth;
using Proyecto_Instituto_API.Services;

namespace Proyecto_Instituto_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var respuesta = await authService.ValidarCredencialesAsync(request);

        if (respuesta is null)
            return Unauthorized("Correo o contraseña incorrectos.");

        return Ok(respuesta);
    }
}