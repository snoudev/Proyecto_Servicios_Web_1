namespace Proyecto_Instituto_API.DTOs.Matricula;

public class PagoInicialResponse
{
    public int IdPagoMatricula { get; set; }
    public int IdAlumno { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string NombreCompletoAlumno { get; set; } = string.Empty;
    public int IdMedioPago { get; set; }
    public string MedioPago { get; set; } = string.Empty;
    public int IdUsuario { get; set; }
    public string UsuarioRegistro { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public bool Utilizado { get; set; }
}

public class AlumnoPagoInicialResponse
{
    public int IdAlumno { get; set; }
    public int IdTipoDocumento { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}

public class CursoMatriculaResponse
{
    public int IdCurso { get; set; }
    public string NombreCurso { get; set; } = string.Empty;
    public decimal PrecioAplicado { get; set; }
}

public class CuotaCronogramaResponse
{
    public int NumeroCuota { get; set; }
    public decimal Monto { get; set; }
}

public class MatriculaResponse
{
    public int IdMatricula { get; set; }
    public string NombreInstituto { get; set; } = string.Empty;
    public DateOnly FechaMatricula { get; set; }

    public int IdAlumno { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string NombreCompletoAlumno { get; set; } = string.Empty;

    public string Carrera { get; set; } = string.Empty;
    public int NumeroCiclo { get; set; }
    public int DuracionMeses { get; set; }
    public string Turno { get; set; } = string.Empty;
    public string Modalidad { get; set; } = string.Empty;

    public int IdPagoMatricula { get; set; }
    public decimal PagoInicial { get; set; }
    public string EstadoPagoInicial { get; set; } = "Pagado";

    public decimal TotalCiclo { get; set; }
    public List<CursoMatriculaResponse> Cursos { get; set; } = [];
    public List<CuotaCronogramaResponse> CronogramaMensual { get; set; } = [];
}