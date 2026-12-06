using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Matricula;
using Proyecto_Instituto_API.Models.Entities;

namespace Proyecto_Instituto_API.Services;

public class PagoMatriculaService(InstitutoDbContext context)
{
    private const decimal MontoPagoInicial = 200.00m;

    public async Task<AlumnoPagoInicialResponse?> BuscarAlumnoPorDocumentoAsync(
        int idTipoDocumento,
        string documento)
    {
        documento = documento.Trim();

        return await context.Alumnos
            .AsNoTracking()
            .Where(a =>
                a.IdTipoDocumento == idTipoDocumento &&
                a.Documento == documento)
            .Select(a => new AlumnoPagoInicialResponse
            {
                IdAlumno = a.IdAlumno,
                IdTipoDocumento = a.IdTipoDocumento,
                TipoDocumento = a.TipoDocumento.Nombre,
                Documento = a.Documento,
                Nombres = a.Nombres,
                Apellidos = a.Apellidos,
                Telefono = a.Telefono,
                Correo = a.Correo
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PagoInicialResponse?> ObtenerPorIdAsync(int idPagoMatricula)
    {
        return await context.PagosMatricula
            .AsNoTracking()
            .Where(p => p.IdPagoMatricula == idPagoMatricula)
            .Select(p => new PagoInicialResponse
            {
                IdPagoMatricula = p.IdPagoMatricula,
                IdAlumno = p.IdAlumno,
                TipoDocumento = p.Alumno.TipoDocumento.Nombre,
                Documento = p.Alumno.Documento,
                NombreCompletoAlumno = p.Alumno.Nombres + " " + p.Alumno.Apellidos,
                IdMedioPago = p.IdMedioPago,
                MedioPago = p.MedioPago.Nombre,
                IdUsuario = p.IdUsuario,
                UsuarioRegistro = p.Usuario.NombreCompleto,
                Monto = p.Monto,
                FechaPago = p.FechaPago,
                Utilizado = p.Matriculas.Any()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<PagoInicialResponse>> ListarPendientesPorAlumnoAsync(int idAlumno)
    {
        return await context.PagosMatricula
            .AsNoTracking()
            .Where(p => p.IdAlumno == idAlumno && !p.Matriculas.Any())
            .OrderByDescending(p => p.IdPagoMatricula)
            .Select(p => new PagoInicialResponse
            {
                IdPagoMatricula = p.IdPagoMatricula,
                IdAlumno = p.IdAlumno,
                TipoDocumento = p.Alumno.TipoDocumento.Nombre,
                Documento = p.Alumno.Documento,
                NombreCompletoAlumno = p.Alumno.Nombres + " " + p.Alumno.Apellidos,
                IdMedioPago = p.IdMedioPago,
                MedioPago = p.MedioPago.Nombre,
                IdUsuario = p.IdUsuario,
                UsuarioRegistro = p.Usuario.NombreCompleto,
                Monto = p.Monto,
                FechaPago = p.FechaPago,
                Utilizado = false
            })
            .ToListAsync();
    }

    public async Task<PagoInicialResponse> RegistrarAsync(RegistrarPagoInicialRequest request)
    {
        var documento = request.Documento.Trim();

        var medioPago = await context.MediosPago
            .FirstOrDefaultAsync(m => m.IdMedioPago == request.IdMedioPago);

        if (medioPago is null)
            throw new ArgumentException("El medio de pago seleccionado no existe.");

        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == request.IdUsuario);

        if (usuario is null)
            throw new ArgumentException("El usuario que registra el pago no existe.");

        if (!usuario.Estado)
            throw new InvalidOperationException("El usuario se encuentra inactivo.");

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var alumno = await context.Alumnos
                .Include(a => a.TipoDocumento)
                .FirstOrDefaultAsync(a =>
                    a.IdTipoDocumento == request.IdTipoDocumento &&
                    a.Documento == documento);

            if (alumno is null)
            {
                if (string.IsNullOrWhiteSpace(request.Nombres) ||
                    string.IsNullOrWhiteSpace(request.Apellidos))
                {
                    throw new ArgumentException(
                        "Debe ingresar los nombres y apellidos de la persona."
                    );
                }

                var tipoDocumento = await context.TiposDocumento
                    .FirstOrDefaultAsync(t =>
                        t.IdTipoDocumento == request.IdTipoDocumento);

                if (tipoDocumento is null)
                    throw new ArgumentException("El tipo de documento seleccionado no existe.");

                alumno = new Alumno
                {
                    IdTipoDocumento = tipoDocumento.IdTipoDocumento,
                    Documento = documento,
                    Nombres = request.Nombres.Trim(),
                    Apellidos = request.Apellidos.Trim(),
                    Telefono = request.Telefono?.Trim(),
                    Correo = request.Correo?.Trim(),
                    Estado = true
                };

                context.Alumnos.Add(alumno);
                await context.SaveChangesAsync();

                alumno.TipoDocumento = tipoDocumento;
            }
            else if (!alumno.Estado)
            {
                throw new InvalidOperationException(
                    "La persona tiene un registro de alumno inactivo y no puede registrar pagos."
                );
            }

            var tienePagoPendiente = await context.PagosMatricula
                .AnyAsync(p =>
                    p.IdAlumno == alumno.IdAlumno &&
                    !p.Matriculas.Any());

            if (tienePagoPendiente)
            {
                throw new InvalidOperationException(
                    "El alumno ya tiene un pago inicial pendiente de matrícula. Continúe con ese pago."
                );
            }

            var entidad = new PagoMatricula
            {
                IdAlumno = alumno.IdAlumno,
                IdMedioPago = medioPago.IdMedioPago,
                IdUsuario = usuario.IdUsuario,
                Monto = MontoPagoInicial,
                FechaPago = DateTime.Now
            };

            context.PagosMatricula.Add(entidad);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new PagoInicialResponse
            {
                IdPagoMatricula = entidad.IdPagoMatricula,
                IdAlumno = alumno.IdAlumno,
                TipoDocumento = alumno.TipoDocumento.Nombre,
                Documento = alumno.Documento,
                NombreCompletoAlumno = $"{alumno.Nombres} {alumno.Apellidos}",
                IdMedioPago = medioPago.IdMedioPago,
                MedioPago = medioPago.Nombre,
                IdUsuario = usuario.IdUsuario,
                UsuarioRegistro = usuario.NombreCompleto,
                Monto = entidad.Monto,
                FechaPago = entidad.FechaPago,
                Utilizado = false
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
