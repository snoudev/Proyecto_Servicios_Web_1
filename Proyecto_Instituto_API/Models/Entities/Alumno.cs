namespace Proyecto_Instituto_API.Models.Entities;

public class Alumno
{
    public int IdAlumno { get; set; }
    public int IdTipoDocumento { get; set; }
    public string Documento { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Estado { get; set; }
    public DateOnly CreadoEn { get; set; }

    public TipoDocumento TipoDocumento { get; set; } = null!;
    public List<Matricula> Matriculas { get; set; } = new();
    public List<PagoMatricula> PagosMatricula { get; set; } = new();
}