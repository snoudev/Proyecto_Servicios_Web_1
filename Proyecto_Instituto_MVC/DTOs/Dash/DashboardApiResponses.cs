namespace Proyecto_Instituto_MVC.DTOs.Dash;

public class DashboardApiResponse
{
    public DashboardResumenApiResponse Resumen { get; set; } = new();
    public List<MatriculaPorCarreraApiResponse> MatriculasPorCarrera { get; set; } = new();
    public List<ActividadRecienteApiResponse> ActividadReciente { get; set; } = new();
}

public class DashboardResumenApiResponse
{
    public int TotalAlumnosActivos { get; set; }
    public int TotalAlumnosInactivos { get; set; }
    public int TotalMatriculasConfirmadas { get; set; }
    public int TotalPagosIniciales { get; set; }
    public int PagosPendientesDeMatricula { get; set; }
    public decimal MontoTotalPagosIniciales { get; set; }
    public decimal TotalRecaudacionCiclos { get; set; }
}

public class MatriculaPorCarreraApiResponse
{
    public int IdCarrera { get; set; }
    public string Carrera { get; set; } = string.Empty;
    public int CantidadMatriculas { get; set; }
    public decimal TotalCiclo { get; set; }
}

public class ActividadRecienteApiResponse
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
