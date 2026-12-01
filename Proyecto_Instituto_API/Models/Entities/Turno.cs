namespace Proyecto_Instituto_API.Models.Entities;

public class Turno
{
    public int IdTurno { get; set; }
    public string Nombre { get; set; } = "";

    public List<Matricula> Matriculas { get; set; } = new();
}