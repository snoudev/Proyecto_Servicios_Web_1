using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.Models.Entities;
using Proyecto_Instituto_API.Services.Implementations;
using Proyecto_Instituto_API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Servicios de la API
builder.Services.AddControllers();

// Conexión a SQL Server
builder.Services.AddDbContext<InstitutoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAlumnoService, AlumnoService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Servicio para gestionar hashes de contraseñas
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Aquí agregaremos la configuración de autenticación y autorización.

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Aquí agregaremos los middlewares de autenticación y autorización.

app.MapControllers();

app.Run();