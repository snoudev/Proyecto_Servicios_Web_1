using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Auth;
using Proyecto_Instituto_API.Models.Entities;
using Proyecto_Instituto_API.Services.Interfaces;

namespace Proyecto_Instituto_API.Services.Implementations;

public class AuthService(InstitutoDbContext context,IPasswordHasher<Usuario> passwordHasher) : IAuthService
{
    public async Task<LoginResponse?> ValidarCredencialesAsync(LoginRequest request)
    {
        var correo = request.Correo.Trim().ToLower();

        var usuario = await context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo);

        if (usuario is null || !usuario.Estado)
        {
            return null;
        }

        var resultado = passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            request.Password
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return new LoginResponse
        {
            IdUsuario = usuario.IdUsuario,
            NombreCompleto = usuario.NombreCompleto,
            Correo = usuario.Correo,
            Rol = usuario.Rol.Nombre
        };
    }
}
