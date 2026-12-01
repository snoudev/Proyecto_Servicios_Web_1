namespace Proyecto_Instituto_API.Models.Entities;

public class Matricula
{
    public int IdMatricula { get; set; }
    public int IdAlumno { get; set; }
    public int IdMalla { get; set; }
    public int IdTurno { get; set; }
    public int IdModalidad { get; set; }
    public int IdPagoMatricula { get; set; }
    public int IdUsuario { get; set; }
    public decimal TotalCiclo { get; set; }
    public DateOnly FechaMatricula { get; set; }

    public Alumno Alumno { get; set; } = null!;
    public MallaCurricular MallaCurricular { get; set; } = null!;
    public Turno Turno { get; set; } = null!;
    public Modalidad Modalidad { get; set; } = null!;
    public PagoMatricula PagoMatricula { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public List<DetalleMatricula> DetallesMatriculas { get; set; } = new();
}