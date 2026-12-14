namespace Proyecto_Instituto_API.Models.Entities;

public class Usuario
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string NombreCompleto { get; set; } = "";
    public string Correo { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool Estado { get; set; }
    public DateOnly CreadoEn { get; set; }

    public Rol Rol { get; set; } = null!;
    public List<Matricula> Matriculas { get; set; } = new();
    public List<PagoMatricula> PagosMatricula { get; set; } = new();
}