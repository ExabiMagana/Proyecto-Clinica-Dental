using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Tratamientos;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class TratamientoService
{
    private static readonly HashSet<string> DientesValidos = new()
    {
        "11","12","13","14","15","16","17","18",
        "21","22","23","24","25","26","27","28",
        "31","32","33","34","35","36","37","38",
        "41","42","43","44","45","46","47","48",
        "51","52","53","54","55", "61","62","63","64","65",
        "71","72","73","74","75", "81","82","83","84","85"
    };

    private static readonly Dictionary<string, string[]> TransicionesValidas = new()
    {
        ["Pendiente"] = new[] { "EnProceso", "Completado", "Cancelado" },
        ["EnProceso"] = new[] { "Completado", "Cancelado" },
        ["Completado"] = Array.Empty<string>(),
        ["Cancelado"] = Array.Empty<string>()
    };

    private readonly ClinicaDentalDbContext _db;

    public TratamientoService(ClinicaDentalDbContext db)
    {
        _db = db;
    }


    public async Task<List<TipoTratamientoDto>> ObtenerTiposAsync()
    {
        return await _db.TiposTratamiento
            .AsNoTracking()
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .Select(t => new TipoTratamientoDto { Id = t.Id, Nombre = t.Nombre })
            .ToListAsync();
    }

    public async Task<TipoTratamientoDto?> ObtenerOCrearTipoAsync(string nombre)
    {
        await using var transaccion = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var normalizado = nombre.ToUpperInvariant();
        var tipo = await _db.TiposTratamiento.FirstOrDefaultAsync(t => t.Nombre.ToUpper() == normalizado);
        if (tipo is { Activo: false }) return null;
        if (tipo is null)
        {
            tipo = new TipoTratamiento { Nombre = nombre, Activo = true };
            _db.TiposTratamiento.Add(tipo);
            await _db.SaveChangesAsync();
        }
        await transaccion.CommitAsync();
        return new TipoTratamientoDto { Id = tipo.Id, Nombre = tipo.Nombre };
    }

    public async Task<List<EstadoTratamientoDto>> ObtenerEstadosAsync()
    {
        return await _db.EstadosTratamiento
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Select(e => new EstadoTratamientoDto { Id = e.Id, Nombre = e.Nombre })
            .ToListAsync();
    }


    public async Task<PagedResultDto<TratamientoDto>> ListarAsync(TratamientoFiltroDto filtro)
    {
        var query = _db.Tratamientos
            .AsNoTracking()
            .Include(t => t.Paciente)
            .Include(t => t.Consulta)
            .Include(t => t.TipoTratamiento)
            .Include(t => t.EstadoTratamiento)
            .AsQueryable();

        if (filtro.PacienteId.HasValue)
            query = query.Where(t => t.PacienteId == filtro.PacienteId.Value);

        if (filtro.ConsultaId.HasValue)
            query = query.Where(t => t.ConsultaId == filtro.ConsultaId.Value);

        if (filtro.TipoTratamientoId.HasValue)
            query = query.Where(t => t.TipoTratamientoId == filtro.TipoTratamientoId.Value);

        if (filtro.EstadoTratamientoId.HasValue)
            query = query.Where(t => t.EstadoTratamientoId == filtro.EstadoTratamientoId.Value);

        if (!string.IsNullOrWhiteSpace(filtro.NumeroDiente))
            query = query.Where(t => t.NumeroDiente == filtro.NumeroDiente);

        if (filtro.Desde.HasValue)
            query = query.Where(t => t.FechaInicio >= filtro.Desde.Value.Date);

        if (filtro.Hasta.HasValue)
        {
            var hasta = filtro.Hasta.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(t => t.FechaInicio <= hasta);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(t =>
                (t.Descripcion != null && t.Descripcion.Contains(texto)) ||
                (t.Observaciones != null && t.Observaciones.Contains(texto)));
        }

        query = query.OrderByDescending(t => t.FechaInicio);

        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch { < 1 => 20, > 100 => 100, _ => filtro.Tamano };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(t => Mapear(t))
            .ToListAsync();

        return new PagedResultDto<TratamientoDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }


    public async Task<(List<TratamientoDto>? tratamientos, bool notFound)> ObtenerPorPacienteAsync(int pacienteId)
    {
        var existe = await _db.Pacientes.AnyAsync(p => p.Id == pacienteId);
        if (!existe)
            return (null, true);

        var lista = await _db.Tratamientos
            .AsNoTracking()
            .Include(t => t.Paciente)
            .Include(t => t.Consulta)
            .Include(t => t.TipoTratamiento)
            .Include(t => t.EstadoTratamiento)
            .Where(t => t.PacienteId == pacienteId)
            .OrderByDescending(t => t.FechaInicio)
            .Select(t => Mapear(t))
            .ToListAsync();

        return (lista, false);
    }


    public async Task<List<TratamientoDto>> ObtenerPendientesAsync()
    {
        return await _db.Tratamientos
            .AsNoTracking()
            .Include(t => t.Paciente)
            .Include(t => t.Consulta)
            .Include(t => t.TipoTratamiento)
            .Include(t => t.EstadoTratamiento)
            .Where(t => t.EstadoTratamiento.Nombre == "Pendiente" ||
                        t.EstadoTratamiento.Nombre == "EnProceso")
            .OrderBy(t => t.FechaInicio)
            .Select(t => Mapear(t))
            .ToListAsync();
    }


    public async Task<TratamientoDto?> ObtenerAsync(int id)
    {
        var t = await _db.Tratamientos
            .AsNoTracking()
            .Include(x => x.Paciente)
            .Include(x => x.Consulta)
            .Include(x => x.TipoTratamiento)
            .Include(x => x.EstadoTratamiento)
            .FirstOrDefaultAsync(x => x.Id == id);

        return t == null ? null : Mapear(t);
    }

    // CREAR
    public async Task<(TratamientoDto? tratamiento, string? error)> CrearAsync(TratamientoCreateDto dto)
    {
        // Validar paciente
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == dto.PacienteId);
        if (paciente == null)
            return (null, "El paciente indicado no existe.");
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.");

        // Validar tipo de tratamiento
        var tipo = await _db.TiposTratamiento.FirstOrDefaultAsync(t => t.Id == dto.TipoTratamientoId);
        if (tipo == null || !tipo.Activo)
            return (null, "El tipo de tratamiento indicado no existe o está inactivo.");

        // Validar consulta (si viene)
        if (dto.ConsultaId.HasValue)
        {
            var consulta = await _db.Consultas
                .FirstOrDefaultAsync(c => c.Id == dto.ConsultaId.Value);
            if (consulta == null)
                return (null, "La consulta indicada no existe.");
            if (consulta.PacienteId != dto.PacienteId)
                return (null, "La consulta no pertenece al paciente indicado.");
        }

        // Validar diente (si viene)
        if (!string.IsNullOrWhiteSpace(dto.NumeroDiente) && !DientesValidos.Contains(dto.NumeroDiente))
            return (null, $"El número de pieza '{dto.NumeroDiente}' no es válido. Usa un número del odontograma.");

        // Validar fechas
        if (dto.FechaEstimadaFin.HasValue && dto.FechaEstimadaFin.Value.Date < dto.FechaInicio.Date)
            return (null, "La fecha estimada de fin no puede ser anterior a la fecha de inicio.");

        // Estado Pendiente
        var estadoPendiente = await _db.EstadosTratamiento
            .FirstOrDefaultAsync(e => e.Nombre == "Pendiente");
        if (estadoPendiente == null)
            return (null, "No existe el estado 'Pendiente' en el catálogo.");

        var tratamiento = new Tratamiento
        {
            PacienteId = dto.PacienteId,
            ConsultaId = dto.ConsultaId,
            TipoTratamientoId = dto.TipoTratamientoId,
            EstadoTratamientoId = estadoPendiente.Id,
            NumeroDiente = string.IsNullOrWhiteSpace(dto.NumeroDiente) ? null : dto.NumeroDiente,
            Descripcion = dto.Descripcion?.Trim(),
            FechaInicio = dto.FechaInicio,
            FechaEstimadaFin = dto.FechaEstimadaFin,
            Observaciones = dto.Observaciones?.Trim(),
            Costo = dto.Costo
        };

        _db.Tratamientos.Add(tratamiento);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(tratamiento.Id), null);
    }

    // ACTUALIZAR
    public async Task<(TratamientoDto? tratamiento, string? error, bool notFound)> ActualizarAsync(int id, TratamientoUpdateDto dto)
    {
        var tratamiento = await _db.Tratamientos
            .Include(t => t.EstadoTratamiento)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tratamiento == null)
            return (null, null, true);

        if (tratamiento.EstadoTratamiento.Nombre == "Completado")
            return (null, "No se puede editar un tratamiento Completado.", false);

        // Validar tipo
        var tipo = await _db.TiposTratamiento.FirstOrDefaultAsync(t => t.Id == dto.TipoTratamientoId);
        if (tipo == null || !tipo.Activo)
            return (null, "El tipo de tratamiento indicado no existe o está inactivo.", false);

        // Validar consulta (si viene)
        if (dto.ConsultaId.HasValue)
        {
            var consulta = await _db.Consultas
                .FirstOrDefaultAsync(c => c.Id == dto.ConsultaId.Value);
            if (consulta == null)
                return (null, "La consulta indicada no existe.", false);
            if (consulta.PacienteId != tratamiento.PacienteId)
                return (null, "La consulta no pertenece al paciente del tratamiento.", false);
        }

        // Validar diente
        if (!string.IsNullOrWhiteSpace(dto.NumeroDiente) && !DientesValidos.Contains(dto.NumeroDiente))
            return (null, $"Número de diente inválido: '{dto.NumeroDiente}'.", false);

        // Validar fechas
        if (dto.FechaEstimadaFin.HasValue && dto.FechaEstimadaFin.Value.Date < dto.FechaInicio.Date)
            return (null, "La fecha estimada de fin no puede ser anterior a la fecha de inicio.", false);

        tratamiento.ConsultaId = dto.ConsultaId;
        tratamiento.TipoTratamientoId = dto.TipoTratamientoId;
        tratamiento.NumeroDiente = string.IsNullOrWhiteSpace(dto.NumeroDiente) ? null : dto.NumeroDiente;
        tratamiento.Descripcion = dto.Descripcion?.Trim();
        tratamiento.FechaInicio = dto.FechaInicio;
        tratamiento.FechaEstimadaFin = dto.FechaEstimadaFin;
        tratamiento.Observaciones = dto.Observaciones?.Trim();
        tratamiento.Costo = dto.Costo;

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(tratamiento.Id), null, false);
    }


    public async Task<(TratamientoDto? tratamiento, string? error, bool notFound)> CambiarEstadoAsync(int id, CambiarEstadoTratamientoDto dto)
    {
        var tratamiento = await _db.Tratamientos
            .Include(t => t.EstadoTratamiento)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tratamiento == null)
            return (null, null, true);

        var nuevoEstado = await _db.EstadosTratamiento
            .FirstOrDefaultAsync(e => e.Id == dto.EstadoTratamientoId);

        if (nuevoEstado == null)
            return (null, "El estado indicado no existe.", false);

        if (nuevoEstado.Id == tratamiento.EstadoTratamientoId)
            return (await ObtenerAsync(tratamiento.Id), null, false);

        if (!TransicionesValidas.TryGetValue(tratamiento.EstadoTratamiento.Nombre, out var permitidos))
            return (null, $"Estado actual desconocido: '{tratamiento.EstadoTratamiento.Nombre}'.", false);

        if (!permitidos.Contains(nuevoEstado.Nombre))
            return (null, $"No se puede pasar de '{tratamiento.EstadoTratamiento.Nombre}' a '{nuevoEstado.Nombre}'.", false);

        tratamiento.EstadoTratamientoId = nuevoEstado.Id;

        if (nuevoEstado.Nombre is "Completado" or "Cancelado")
        {
            if (!tratamiento.FechaFinReal.HasValue)
                tratamiento.FechaFinReal = DateTime.Now;
        }

        if (!string.IsNullOrWhiteSpace(dto.Observaciones))
            tratamiento.Observaciones = dto.Observaciones.Trim();

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(tratamiento.Id), null, false);
    }


    private static TratamientoDto Mapear(Tratamiento t) => new()
    {
        Id = t.Id,
        PacienteId = t.PacienteId,
        PacienteNombre = $"{t.Paciente.Nombres} {t.Paciente.Apellidos}".Trim(),
        ConsultaId = t.ConsultaId,
        ConsultaFecha = t.Consulta?.Fecha,
        TipoTratamientoId = t.TipoTratamientoId,
        TipoTratamientoNombre = t.TipoTratamiento.Nombre,
        EstadoTratamientoId = t.EstadoTratamientoId,
        EstadoTratamientoNombre = t.EstadoTratamiento.Nombre,
        NumeroDiente = t.NumeroDiente,
        Descripcion = t.Descripcion,
        FechaInicio = t.FechaInicio,
        FechaEstimadaFin = t.FechaEstimadaFin,
        FechaFinReal = t.FechaFinReal,
        Observaciones = t.Observaciones,
        Costo = t.Costo
    };
}
