using System.ComponentModel.DataAnnotations;

namespace Proyecto_Instituto_API.DTOs.Alumnos;

public class AlumnoDto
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

public class CrearAlumnoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de documento válido.")]
    public int IdTipoDocumento { get; set; }

    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "El documento debe tener entre 6 y 20 caracteres.")]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Los nombres deben tener entre 2 y 100 caracteres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 100 caracteres.")]
    public string Apellidos { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Ingrese un número de teléfono válido.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres.")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [StringLength(120, ErrorMessage = "El correo no puede exceder los 120 caracteres.")]
    public string? Correo { get; set; }
}

public class ActualizarAlumnoDto : CrearAlumnoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del alumno no es válido.")]
    public int IdAlumno { get; set; }

    public bool Estado { get; set; } = true;
}

public class CambiarEstadoAlumnoDto
{
    [Range(1, int.MaxValue)]
    public int IdAlumno { get; set; }

    public bool Estado { get; set; }
}