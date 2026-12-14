
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Alumno;
using Proyecto_Instituto_API.Models.Entities;

namespace Proyecto_Instituto_API.Services;

public class AlumnoService(InstitutoDbContext context)
{
    public async Task<List<AlumnoResponse>> ListarAsync(string? buscar = null, bool? estado = null)
    {
        var query = context.Alumnos
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var filtro = buscar.Trim();

            query = query.Where(a =>
                a.Documento.Contains(filtro) ||
                a.Nombres.Contains(filtro) ||
                a.Apellidos.Contains(filtro) ||
                (a.Correo != null && a.Correo.Contains(filtro)));
        }

        if (estado.HasValue)
        {
            query = query.Where(a => a.Estado == estado.Value);
        }

        return await query
            .OrderByDescending(a => a.IdAlumno)
            .Select(a => new AlumnoResponse
            {
                IdAlumno = a.IdAlumno,
                IdTipoDocumento = a.IdTipoDocumento,
                TipoDocumento = a.TipoDocumento.Nombre,
                Documento = a.Documento,
                Nombres = a.Nombres,
                Apellidos = a.Apellidos,
                Telefono = a.Telefono,
                Correo = a.Correo,
                Estado = a.Estado,
                CreadoEn = a.CreadoEn
            })
            .ToListAsync();
    }

    public async Task<AlumnoResponse?> ObtenerPorIdAsync(int idAlumno)
    {
        return await context.Alumnos
            .AsNoTracking()
            .Where(a => a.IdAlumno == idAlumno)
            .Select(a => new AlumnoResponse
            {
                IdAlumno = a.IdAlumno,
                IdTipoDocumento = a.IdTipoDocumento,
                TipoDocumento = a.TipoDocumento.Nombre,
                Documento = a.Documento,
                Nombres = a.Nombres,
                Apellidos = a.Apellidos,
                Telefono = a.Telefono,
                Correo = a.Correo,
                Estado = a.Estado,
                CreadoEn = a.CreadoEn
            })
            .FirstOrDefaultAsync();
    }

    public async Task<AlumnoResponse> CrearAsync(CrearAlumnoRequest request)
    {
        var documentoLimpio = request.Documento.Trim();

        var tipoDoc = await context.TiposDocumento
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdTipoDocumento == request.IdTipoDocumento);

        if (tipoDoc is null)
            throw new ArgumentException("El tipo de documento seleccionado no existe.");

        var existeDocumento = await context.Alumnos.AnyAsync(a =>
            a.IdTipoDocumento == request.IdTipoDocumento &&
            a.Documento == documentoLimpio);

        if (existeDocumento)
            throw new InvalidOperationException("Ya existe un alumno registrado con ese número y tipo de documento.");

        var entidad = new Alumno
        {
            IdTipoDocumento = request.IdTipoDocumento,
            Documento = documentoLimpio,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim(),
            Correo = string.IsNullOrWhiteSpace(request.Correo) ? null : request.Correo.Trim(),
            Estado = true,
            CreadoEn = DateOnly.FromDateTime(DateTime.Today)
        };

        context.Alumnos.Add(entidad);
        await context.SaveChangesAsync();

        return new AlumnoResponse
        {
            IdAlumno = entidad.IdAlumno,
            IdTipoDocumento = entidad.IdTipoDocumento,
            TipoDocumento = tipoDoc.Nombre,
            Documento = entidad.Documento,
            Nombres = entidad.Nombres,
            Apellidos = entidad.Apellidos,
            Telefono = entidad.Telefono,
            Correo = entidad.Correo,
            Estado = entidad.Estado,
            CreadoEn = entidad.CreadoEn
        };
    }

    public async Task<bool> ActualizarAsync(ActualizarAlumnoRequest request)
    {
        var entidad = await context.Alumnos
            .FirstOrDefaultAsync(a => a.IdAlumno == request.IdAlumno);

        if (entidad is null)
            return false;

        var existeTipoDoc = await context.TiposDocumento
            .AnyAsync(t => t.IdTipoDocumento == request.IdTipoDocumento);

        if (!existeTipoDoc)
            throw new ArgumentException("El tipo de documento seleccionado no existe.");

        var documentoLimpio = request.Documento.Trim();

        var duplicado = await context.Alumnos.AnyAsync(a =>
            a.IdAlumno != request.IdAlumno &&
            a.IdTipoDocumento == request.IdTipoDocumento &&
            a.Documento == documentoLimpio);

        if (duplicado)
            throw new InvalidOperationException("Otro alumno ya tiene registrado ese número y tipo de documento.");

        entidad.IdTipoDocumento = request.IdTipoDocumento;
        entidad.Documento = documentoLimpio;
        entidad.Nombres = request.Nombres.Trim();
        entidad.Apellidos = request.Apellidos.Trim();
        entidad.Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim();
        entidad.Correo = string.IsNullOrWhiteSpace(request.Correo) ? null : request.Correo.Trim();
        entidad.Estado = request.Estado;

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CambiarEstadoAsync(int idAlumno, bool estado)
    {
        var entidad = await context.Alumnos
            .FirstOrDefaultAsync(a => a.IdAlumno == idAlumno);

        if (entidad is null)
            return false;

        entidad.Estado = estado;

        await context.SaveChangesAsync();

        return true;
    }
}
