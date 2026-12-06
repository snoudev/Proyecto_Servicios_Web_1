using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Matricula;
using Proyecto_Instituto_API.Models.Entities;

namespace Proyecto_Instituto_API.Services;

public class MatriculaService(InstitutoDbContext context)
{
    private const int NumeroCicloActual = 1;
    private const string RolAgenteVentanilla = "Agente de Ventanilla";

    public async Task<List<MatriculaResponse>> ListarAsync(string? buscar = null)
    {
        var query = context.Matriculas
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var filtro = buscar.Trim();
            query = query.Where(m =>
                m.Alumno.Documento.Contains(filtro) ||
                m.Alumno.Nombres.Contains(filtro) ||
                m.Alumno.Apellidos.Contains(filtro) ||
                m.MallaCurricular.Carrera.Nombre.Contains(filtro));
        }

        var matriculas = await query
            .OrderByDescending(m => m.IdMatricula)
            .Select(m => new
            {
                m.IdMatricula,
                m.FechaMatricula,
                m.IdAlumno,
                TipoDocumento = m.Alumno.TipoDocumento.Nombre,
                m.Alumno.Documento,
                NombreCompletoAlumno = m.Alumno.Nombres + " " + m.Alumno.Apellidos,
                Carrera = m.MallaCurricular.Carrera.Nombre,
                m.MallaCurricular.Ciclo.NumeroCiclo,
                m.MallaCurricular.Ciclo.DuracionMeses,
                Turno = m.Turno.Nombre,
                Modalidad = m.Modalidad.Nombre,
                m.IdPagoMatricula,
                PagoInicial = m.PagoMatricula.Monto,
                m.TotalCiclo,
                Cursos = m.DetallesMatriculas.Select(d => new CursoMatriculaResponse
                {
                    IdCurso = d.IdCurso,
                    NombreCurso = d.Curso.Nombre,
                    PrecioAplicado = d.PrecioAplicado
                }).ToList()
            })
            .ToListAsync();

        return matriculas.Select(m => MapearRespuesta(
            idMatricula: m.IdMatricula,
            fechaMatricula: m.FechaMatricula,
            idAlumno: m.IdAlumno,
            tipoDocumento: m.TipoDocumento,
            documento: m.Documento,
            nombreCompletoAlumno: m.NombreCompletoAlumno,
            carrera: m.Carrera,
            numeroCiclo: m.NumeroCiclo,
            duracionMeses: m.DuracionMeses,
            turno: m.Turno,
            modalidad: m.Modalidad,
            idPagoMatricula: m.IdPagoMatricula,
            pagoInicial: m.PagoInicial,
            totalCiclo: m.TotalCiclo,
            cursos: m.Cursos
        )).ToList();
    }

    public async Task<MatriculaResponse?> ObtenerPorIdAsync(int idMatricula)
    {
        var m = await context.Matriculas
            .AsNoTracking()
            .Where(x => x.IdMatricula == idMatricula)
            .Select(x => new
            {
                x.IdMatricula,
                x.FechaMatricula,
                x.IdAlumno,
                TipoDocumento = x.Alumno.TipoDocumento.Nombre,
                x.Alumno.Documento,
                NombreCompletoAlumno = x.Alumno.Nombres + " " + x.Alumno.Apellidos,
                Carrera = x.MallaCurricular.Carrera.Nombre,
                x.MallaCurricular.Ciclo.NumeroCiclo,
                x.MallaCurricular.Ciclo.DuracionMeses,
                Turno = x.Turno.Nombre,
                Modalidad = x.Modalidad.Nombre,
                x.IdPagoMatricula,
                PagoInicial = x.PagoMatricula.Monto,
                x.TotalCiclo,
                Cursos = x.DetallesMatriculas.Select(d => new CursoMatriculaResponse
                {
                    IdCurso = d.IdCurso,
                    NombreCurso = d.Curso.Nombre,
                    PrecioAplicado = d.PrecioAplicado
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (m is null)
            return null;

        return MapearRespuesta(
            idMatricula: m.IdMatricula,
            fechaMatricula: m.FechaMatricula,
            idAlumno: m.IdAlumno,
            tipoDocumento: m.TipoDocumento,
            documento: m.Documento,
            nombreCompletoAlumno: m.NombreCompletoAlumno,
            carrera: m.Carrera,
            numeroCiclo: m.NumeroCiclo,
            duracionMeses: m.DuracionMeses,
            turno: m.Turno,
            modalidad: m.Modalidad,
            idPagoMatricula: m.IdPagoMatricula,
            pagoInicial: m.PagoInicial,
            totalCiclo: m.TotalCiclo,
            cursos: m.Cursos
        );
    }

    public async Task<MatriculaResponse> ConfirmarAsync(ConfirmarMatriculaRequest request)
    {
        var alumno = await context.Alumnos
            .AsNoTracking()
            .Include(a => a.TipoDocumento)
            .FirstOrDefaultAsync(a => a.IdAlumno == request.IdAlumno);

        if (alumno is null)
            throw new ArgumentException("El alumno seleccionado no existe.");

        if (!alumno.Estado)
            throw new InvalidOperationException("El alumno se encuentra inactivo.");

        var usuario = await context.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.IdUsuario == request.IdUsuario);

        if (usuario is null)
            throw new ArgumentException("El usuario que confirma la matrícula no existe.");

        if (!usuario.Estado)
            throw new InvalidOperationException("El usuario se encuentra inactivo.");

        if (!string.Equals(usuario.Rol.Nombre, RolAgenteVentanilla, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Solo un usuario con rol Agente de Ventanilla puede confirmar matrículas.");

        var turno = await context.Turnos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdTurno == request.IdTurno);

        if (turno is null)
            throw new ArgumentException("El turno seleccionado no existe.");

        var modalidad = await context.Modalidades
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdModalidad == request.IdModalidad);

        if (modalidad is null)
            throw new ArgumentException("La modalidad seleccionada no existe.");

        var pago = await context.PagosMatricula
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPagoMatricula == request.IdPagoMatricula);

        if (pago is null)
            throw new ArgumentException("El pago inicial indicado no existe.");

        if (pago.IdAlumno != request.IdAlumno)
            throw new InvalidOperationException("El pago inicial no corresponde al alumno seleccionado.");

        var pagoYaUtilizado = await context.Matriculas
            .AnyAsync(m => m.IdPagoMatricula == request.IdPagoMatricula);

        if (pagoYaUtilizado)
            throw new InvalidOperationException("El pago inicial ya fue utilizado en otra matrícula.");

        var malla = await context.MallasCurriculares
            .AsNoTracking()
            .Include(m => m.Carrera)
            .Include(m => m.Ciclo)
            .Include(m => m.DetallesMallas)
                .ThenInclude(dm => dm.Curso)
            .FirstOrDefaultAsync(m =>
                m.IdCarrera == request.IdCarrera &&
                m.Ciclo.NumeroCiclo == NumeroCicloActual);

        if (malla is null)
            throw new ArgumentException("No se encontró malla curricular del ciclo 1 para la carrera seleccionada.");

        var cursosMalla = malla.DetallesMallas
            .OrderBy(dm => dm.IdDetalleMalla)
            .Select(dm => dm.Curso)
            .ToList();

        if (cursosMalla.Count == 0)
            throw new InvalidOperationException("La malla curricular seleccionada no tiene cursos asignados.");

        var totalCiclo = cursosMalla.Sum(c => c.PrecioBase);
        var fechaHoy = DateOnly.FromDateTime(DateTime.Today);

        var yaMatriculado = await context.Matriculas
            .AnyAsync(m =>
            m.IdAlumno == request.IdAlumno &&
            m.MallaCurricular.Ciclo.NumeroCiclo == NumeroCicloActual);

        if (yaMatriculado)
            throw new InvalidOperationException("El alumno ya cuenta con una matrícula registrada para este ciclo.");

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var matricula = new Matricula
            {
                IdAlumno = alumno.IdAlumno,
                IdPagoMatricula = pago.IdPagoMatricula,
                IdMalla = malla.IdMalla,
                IdTurno = turno.IdTurno,
                IdModalidad = modalidad.IdModalidad,
                IdUsuario = usuario.IdUsuario,
                FechaMatricula = fechaHoy,
                TotalCiclo = totalCiclo
            };

            context.Matriculas.Add(matricula);
            await context.SaveChangesAsync();

            var detalles = cursosMalla.Select(curso => new DetalleMatricula
            {
                IdMatricula = matricula.IdMatricula,
                IdCurso = curso.IdCurso,
                PrecioAplicado = curso.PrecioBase
            }).ToList();

            context.DetallesMatricula.AddRange(detalles);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            var cursosRespuesta = cursosMalla.Select(c => new CursoMatriculaResponse
            {
                IdCurso = c.IdCurso,
                NombreCurso = c.Nombre,
                PrecioAplicado = c.PrecioBase
            }).ToList();

            return MapearRespuesta(
                idMatricula: matricula.IdMatricula,
                fechaMatricula: matricula.FechaMatricula,
                idAlumno: alumno.IdAlumno,
                tipoDocumento: alumno.TipoDocumento.Nombre,
                documento: alumno.Documento,
                nombreCompletoAlumno: $"{alumno.Nombres} {alumno.Apellidos}",
                carrera: malla.Carrera.Nombre,
                numeroCiclo: malla.Ciclo.NumeroCiclo,
                duracionMeses: malla.Ciclo.DuracionMeses,
                turno: turno.Nombre,
                modalidad: modalidad.Nombre,
                idPagoMatricula: pago.IdPagoMatricula,
                pagoInicial: pago.Monto,
                totalCiclo: matricula.TotalCiclo,
                cursos: cursosRespuesta
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static MatriculaResponse MapearRespuesta(
        int idMatricula,
        DateOnly fechaMatricula,
        int idAlumno,
        string tipoDocumento,
        string documento,
        string nombreCompletoAlumno,
        string carrera,
        int numeroCiclo,
        int duracionMeses,
        string turno,
        string modalidad,
        int idPagoMatricula,
        decimal pagoInicial,
        decimal totalCiclo,
        List<CursoMatriculaResponse> cursos)
    {
        return new MatriculaResponse
        {
            NombreInstituto = "Instituto",
            IdMatricula = idMatricula,
            FechaMatricula = fechaMatricula,
            IdAlumno = idAlumno,
            TipoDocumento = tipoDocumento,
            Documento = documento,
            NombreCompletoAlumno = nombreCompletoAlumno,
            Carrera = carrera,
            NumeroCiclo = numeroCiclo,
            DuracionMeses = duracionMeses,
            Turno = turno,
            Modalidad = modalidad,
            IdPagoMatricula = idPagoMatricula,
            PagoInicial = pagoInicial,
            EstadoPagoInicial = "Pagado",
            TotalCiclo = totalCiclo,
            Cursos = cursos,
            CronogramaMensual = CalcularCronograma(totalCiclo, duracionMeses)
        };
    }

    private static List<CuotaCronogramaResponse> CalcularCronograma(decimal totalCiclo, int duracionMeses)
    {
        if (duracionMeses <= 0)
            return [];

        var cuotaBase = Math.Round(totalCiclo / duracionMeses, 2, MidpointRounding.AwayFromZero);
        var cuotas = new List<CuotaCronogramaResponse>(duracionMeses);

        for (var i = 1; i < duracionMeses; i++)
        {
            cuotas.Add(new CuotaCronogramaResponse
            {
                NumeroCuota = i,
                Monto = cuotaBase
            });
        }

        var sumaPrevias = cuotaBase * (duracionMeses - 1);
        var ultimaCuota = Math.Round(totalCiclo - sumaPrevias, 2, MidpointRounding.AwayFromZero);

        cuotas.Add(new CuotaCronogramaResponse
        {
            NumeroCuota = duracionMeses,
            Monto = ultimaCuota
        });

        return cuotas;
    }
}
