using System.ComponentModel.DataAnnotations;

namespace Proyecto_Instituto_API.DTOs.Matricula;

public class RegistrarPagoInicialRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de documento válido.")]
    public int IdTipoDocumento { get; set; }

    [Required(ErrorMessage = "Debe ingresar el número de documento.")]
    [StringLength(25)]
    public string Documento { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Nombres { get; set; }

    [StringLength(100)]
    public string? Apellidos { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un medio de pago válido.")]
    public int IdMedioPago { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El usuario de registro no es válido.")]
    public int IdUsuario { get; set; }
}

public class ConfirmarMatriculaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un alumno válido.")]
    public int IdAlumno { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un pago de matrícula válido.")]
    public int IdPagoMatricula { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una carrera válida.")]
    public int IdCarrera { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un turno válido.")]
    public int IdTurno { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una modalidad válida.")]
    public int IdModalidad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El usuario de registro no es válido.")]
    public int IdUsuario { get; set; }
}