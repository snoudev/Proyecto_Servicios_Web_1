namespace Proyecto_Instituto_API.Models.Entities;

public class TipoDocumento
{
    public int IdTipoDocumento { get; set; }
    public string Nombre { get; set; } = "";

    public List<Alumno> Alumnos { get; set; } = new();
}