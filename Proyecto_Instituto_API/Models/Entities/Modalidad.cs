namespace Proyecto_Instituto_API.Models.Entities;

public class Modalidad
{
    public int IdModalidad { get; set; }
    public string Nombre { get; set; } = "";

    public List<Matricula> Matriculas { get; set; } = new();
}