using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Alumnos;
using Proyecto_Instituto_API.Models.Entities;
using Proyecto_Instituto_API.Services.Interfaces;

namespace Proyecto_Instituto_API.Services.Implementations;

public class AlumnoService : IAlumnoService
{
    private readonly InstitutoDbContext _context;

    public AlumnoService(InstitutoDbContext context)
    {
        _context = context;
    }

    public async Task<List<AlumnoDto>> ListarAsync(string? buscar = null, bool? estado = null)
    {
        var query = _context.Alumnos
            .AsNoTracking()
            .Include(a => a.TipoDocumento)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var filtro = buscar.Trim().ToLower();
            query = query.Where(a =>
                a.Documento.ToLower().Contains(filtro) ||
                a.Nombres.ToLower().Contains(filtro) ||
                a.Apellidos.ToLower().Contains(filtro) ||
                (a.Correo != null && a.Correo.ToLower().Contains(filtro)));
        }

        if (estado.HasValue)
        {
            query = query.Where(a => a.Estado == estado.Value);
        }

        return await query
            .OrderByDescending(a => a.IdAlumno)
            .Select(a => new AlumnoDto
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

    public async Task<AlumnoDto?> ObtenerPorIdAsync(int idAlumno)
    {
        return await _context.Alumnos
            .AsNoTracking()
            .Include(a => a.TipoDocumento)
            .Where(a => a.IdAlumno == idAlumno)
            .Select(a => new AlumnoDto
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

    public async Task<(bool Ok, string Mensaje, AlumnoDto? Data)> CrearAsync(CrearAlumnoDto dto)
    {
        var documentoLimpio = dto.Documento.Trim();
        var nombresLimpios = dto.Nombres.Trim();
        var apellidosLimpios = dto.Apellidos.Trim();
        var telefonoLimpio = string.IsNullOrWhiteSpace(dto.Telefono) ? null : dto.Telefono.Trim();
        var correoLimpio = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim();

        var tipoDoc = await _context.TiposDocumento
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdTipoDocumento == dto.IdTipoDocumento);

        if (tipoDoc is null)
        {
            return (false, "El tipo de documento seleccionado no existe.", null);
        }

        var existeDocumento = await _context.Alumnos
            .AnyAsync(a => a.IdTipoDocumento == dto.IdTipoDocumento && a.Documento == documentoLimpio);

        if (existeDocumento)
        {
            return (false, "Ya existe un alumno registrado con ese número y tipo de documento.", null);
        }

        var entidad = new Alumno
        {
            IdTipoDocumento = dto.IdTipoDocumento,
            Documento = documentoLimpio,
            Nombres = nombresLimpios,
            Apellidos = apellidosLimpios,
            Telefono = telefonoLimpio,
            Correo = correoLimpio,
            Estado = true,
            CreadoEn = DateOnly.FromDateTime(DateTime.Today)
        };

        _context.Alumnos.Add(entidad);
        await _context.SaveChangesAsync();

        var resultado = new AlumnoDto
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

        return (true, "Alumno registrado correctamente.", resultado);
    }

    public async Task<(bool Ok, string Mensaje)> ActualizarAsync(ActualizarAlumnoDto dto)
    {
        var entidad = await _context.Alumnos.FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno);
        if (entidad is null)
        {
            return (false, "No se encontró el alumno indicado.");
        }

        var existeTipoDoc = await _context.TiposDocumento
            .AnyAsync(t => t.IdTipoDocumento == dto.IdTipoDocumento);

        if (!existeTipoDoc)
        {
            return (false, "El tipo de documento seleccionado no existe.");
        }

        var documentoLimpio = dto.Documento.Trim();
        var duplicado = await _context.Alumnos.AnyAsync(a =>
            a.IdAlumno != dto.IdAlumno &&
            a.IdTipoDocumento == dto.IdTipoDocumento &&
            a.Documento == documentoLimpio);

        if (duplicado)
        {
            return (false, "Otro alumno ya tiene registrado ese número y tipo de documento.");
        }

        entidad.IdTipoDocumento = dto.IdTipoDocumento;
        entidad.Documento = documentoLimpio;
        entidad.Nombres = dto.Nombres.Trim();
        entidad.Apellidos = dto.Apellidos.Trim();
        entidad.Telefono = string.IsNullOrWhiteSpace(dto.Telefono) ? null : dto.Telefono.Trim();
        entidad.Correo = string.IsNullOrWhiteSpace(dto.Correo) ? null : dto.Correo.Trim();
        entidad.Estado = dto.Estado;

        await _context.SaveChangesAsync();
        return (true, "Datos del alumno actualizados correctamente.");
    }

    public async Task<(bool Ok, string Mensaje)> CambiarEstadoAsync(int idAlumno, bool estado)
    {
        var entidad = await _context.Alumnos.FirstOrDefaultAsync(a => a.IdAlumno == idAlumno);
        if (entidad is null)
        {
            return (false, "No se encontró el alumno indicado.");
        }

        entidad.Estado = estado;
        await _context.SaveChangesAsync();

        var accion = estado ? "activado" : "desactivado";
        return (true, $"Alumno {accion} correctamente.");
    }
}