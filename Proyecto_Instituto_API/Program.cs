
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.Models.Entities;
using Proyecto_Instituto_API.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios de la API
builder.Services.AddControllers();

// Conexión a SQL Server
builder.Services.AddDbContext<InstitutoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AlumnoService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<PagoMatriculaService>();
builder.Services.AddScoped<MatriculaService>();

// Servicio para gestionar hashes de contraseñas
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();


app.MapControllers();

app.Run();
