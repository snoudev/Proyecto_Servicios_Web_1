namespace Proyecto_Instituto_API.Models.Entities;

public class MallaCurricular
{
    public int IdMalla { get; set; }
    public int IdCarrera { get; set; }
    public int IdCiclo { get; set; }

    public Carrera Carrera { get; set; } = null!;
    public Ciclo Ciclo { get; set; } = null!;
    public List<DetalleMalla> DetallesMallas { get; set; } = new();
    public List<Matricula> Matriculas { get; set; } = new();
}