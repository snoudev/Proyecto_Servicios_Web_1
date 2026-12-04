namespace Proyecto_Instituto_API.Models.Entities;

public class Rol
{
    public int IdRol { get; set; }
    public string Nombre { get; set; } = "";

    public List<Usuario> Usuarios { get; set; } = new();
}