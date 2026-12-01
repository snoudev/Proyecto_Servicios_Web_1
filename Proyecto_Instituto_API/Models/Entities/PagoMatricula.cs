namespace Proyecto_Instituto_API.Models.Entities;

public class PagoMatricula
{
    public int IdPagoMatricula { get; set; }
    public int IdAlumno { get; set; }
    public int IdMedioPago { get; set; }
    public int IdUsuario { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }

    public Alumno Alumno { get; set; } = null!;
    public MedioPago MedioPago { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public List<Matricula> Matriculas { get; set; } = new();
}