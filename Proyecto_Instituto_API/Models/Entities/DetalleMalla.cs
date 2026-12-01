namespace Proyecto_Instituto_API.Models.Entities;

public class DetalleMalla
{
    public int IdDetalleMalla { get; set; }
    public int IdMalla { get; set; }
    public int IdCurso { get; set; }

    public MallaCurricular MallaCurricular { get; set; } = null!;
    public Curso Curso { get; set; } = null!;
}