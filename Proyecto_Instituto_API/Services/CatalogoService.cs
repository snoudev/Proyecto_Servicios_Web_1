
using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Data;
using Proyecto_Instituto_API.DTOs.Catalogo;

namespace Proyecto_Instituto_API.Services;

public class CatalogoService(InstitutoDbContext context)
{
    public async Task<List<CatalogoItemResponse>> ListarTiposDocumentoAsync()
    {
        return await context.TiposDocumento
            .AsNoTracking()
            .OrderBy(t => t.IdTipoDocumento)
            .Select(t => new CatalogoItemResponse
            {
                Id = t.IdTipoDocumento,
                Nombre = t.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoItemResponse>> ListarCarrerasAsync()
    {
        return await context.Carreras
            .AsNoTracking()
            .OrderBy(c => c.IdCarrera)
            .Select(c => new CatalogoItemResponse
            {
                Id = c.IdCarrera,
                Nombre = c.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoItemResponse>> ListarCiclosAsync()
    {
        return await context.Ciclos
            .AsNoTracking()
            .OrderBy(c => c.NumeroCiclo)
            .Select(c => new CatalogoItemResponse
            {
                Id = c.IdCiclo,
                Nombre = "Ciclo " + c.NumeroCiclo
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoItemResponse>> ListarTurnosAsync()
    {
        return await context.Turnos
            .AsNoTracking()
            .OrderBy(t => t.IdTurno)
            .Select(t => new CatalogoItemResponse
            {
                Id = t.IdTurno,
                Nombre = t.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoItemResponse>> ListarModalidadesAsync()
    {
        return await context.Modalidades
            .AsNoTracking()
            .OrderBy(m => m.IdModalidad)
            .Select(m => new CatalogoItemResponse
            {
                Id = m.IdModalidad,
                Nombre = m.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoItemResponse>> ListarMediosPagoAsync()
    {
        return await context.MediosPago
            .AsNoTracking()
            .OrderBy(m => m.IdMedioPago)
            .Select(m => new CatalogoItemResponse
            {
                Id = m.IdMedioPago,
                Nombre = m.Nombre
            })
            .ToListAsync();
    }
}
