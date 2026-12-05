namespace Proyecto_Instituto_API.DTOs.Alumno;

public class AlumnoResponse
{
    public int IdAlumno { get; set; }
    public int IdTipoDocumento { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Estado { get; set; }
    public DateOnly CreadoEn { get; set; }
}

