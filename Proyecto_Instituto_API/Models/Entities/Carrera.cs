namespace Proyecto_Instituto_API.Models.Entities;

public class Carrera
{
    public int IdCarrera { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }

    public List<MallaCurricular> MallasCurriculares { get; set; } = new();
}