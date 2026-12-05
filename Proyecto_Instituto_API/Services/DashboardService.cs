
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Dash;

namespace Proyecto_Instituto_API.Services;

public class DashboardService(InstitutoDbContext context)
{
    public async Task<DashboardResponse> ObtenerDashboardAsync(int limiteActividad = 10)
    {
        var totalAlumnosActivos = await context.Alumnos
            .CountAsync(a => a.Estado);

        var totalAlumnosInactivos = await context.Alumnos
            .CountAsync(a => !a.Estado);

        var totalMatriculasConfirmadas = await context.Matriculas
            .CountAsync();

        var totalPagosIniciales = await context.PagosMatricula
            .CountAsync();

        var pagosPendientesDeMatricula = await context.PagosMatricula
            .CountAsync(p => !p.Matriculas.Any());

        var montoTotalPagosIniciales = await context.PagosMatricula
            .Select(p => (decimal?)p.Monto)
            .SumAsync() ?? 0m;

        var totalRecaudacionCiclos = await context.Matriculas
            .Select(m => (decimal?)m.TotalCiclo)
            .SumAsync() ?? 0m;

        var matriculasPorCarrera = await context.Matriculas
            .AsNoTracking()
            .GroupBy(m => new
            {
                m.MallaCurricular.Carrera.IdCarrera,
                m.MallaCurricular.Carrera.Nombre
            })
            .Select(g => new MatriculaPorCarreraResponse
            {
                IdCarrera = g.Key.IdCarrera,
                Carrera = g.Key.Nombre,
                CantidadMatriculas = g.Count(),
                TotalCiclo = g.Sum(x => x.TotalCiclo)
            })
            .OrderByDescending(x => x.CantidadMatriculas)
            .ToListAsync();

        var actividadReciente = await context.Matriculas
            .AsNoTracking()
            .OrderByDescending(m => m.IdMatricula)
            .Take(limiteActividad)
            .Select(m => new ActividadRecienteResponse
            {
                IdMatricula = m.IdMatricula,
                FechaMatricula = m.FechaMatricula,
                Alumno = m.Alumno.Apellidos + ", " + m.Alumno.Nombres,
                Documento = m.Alumno.Documento,
                Carrera = m.MallaCurricular.Carrera.Nombre,
                Turno = m.Turno.Nombre,
                Modalidad = m.Modalidad.Nombre,
                TotalCiclo = m.TotalCiclo
            })
            .ToListAsync();

        return new DashboardResponse
        {
            Resumen = new DashboardResumenResponse
            {
                TotalAlumnosActivos = totalAlumnosActivos,
                TotalAlumnosInactivos = totalAlumnosInactivos,
                TotalMatriculasConfirmadas = totalMatriculasConfirmadas,
                TotalPagosIniciales = totalPagosIniciales,
                PagosPendientesDeMatricula = pagosPendientesDeMatricula,
                MontoTotalPagosIniciales = montoTotalPagosIniciales,
                TotalRecaudacionCiclos = totalRecaudacionCiclos
            },
            MatriculasPorCarrera = matriculasPorCarrera,
            ActividadReciente = actividadReciente
        };
    }
}
