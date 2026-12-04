using Proyecto_Instituto_MVC.DTOs.Alumnos;

namespace Proyecto_Instituto_MVC.Services;

public interface IAlumnoService
{
    Task<List<AlumnoDto>> ListarAsync(string? buscar = null, bool? estado = null);
    Task<AlumnoDto?> ObtenerPorIdAsync(int idAlumno);
    Task<(bool Ok, string Mensaje, AlumnoDto? Data)> CrearAsync(CrearAlumnoDto dto);
    Task<(bool Ok, string Mensaje)> ActualizarAsync(ActualizarAlumnoDto dto);
    Task<(bool Ok, string Mensaje)> CambiarEstadoAsync(int idAlumno, bool estado);
    Task<List<TipoDocumentoDto>> ListarTiposDocumentoAsync();
}