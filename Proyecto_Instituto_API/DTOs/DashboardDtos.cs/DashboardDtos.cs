namespace Proyecto_Instituto_API.DTOs.Dashboard;

public class DashboardResumenDto
{
    public int TotalAlumnosActivos { get; set; }
    public int TotalAlumnosInactivos { get; set; }
    public int TotalMatriculasConfirmadas { get; set; }
    public int TotalPagosIniciales { get; set; }
    public int PagosPendientesDeMatricula { get; set; }
    public decimal MontoTotalPagosIniciales { get; set; }
    public decimal TotalRecaudacionCiclos { get; set; }
}

public class MatriculaPorCarreraDto
{
    public int IdCarrera { get; set; }
    public string Carrera { get; set; } = string.Empty;
    public int CantidadMatriculas { get; set; }
    public decimal TotalCiclo { get; set; }
}

public class ActividadRecienteDto
{
    public int IdMatricula { get; set; }
    public DateOnly FechaMatricula { get; set; }
    public string Alumno { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Turno { get; set; } = string.Empty;
    public string Modalidad { get; set; } = string.Empty;
    public decimal TotalCiclo { get; set; }
}

public class DashboardDto
{
    public DashboardResumenDto Resumen { get; set; } = new();
    public List<MatriculaPorCarreraDto> MatriculasPorCarrera { get; set; } = new();
    public List<ActividadRecienteDto> ActividadReciente { get; set; } = new();
}