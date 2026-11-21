using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Citas;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class CitaService
{
    private const int DuracionMinimaMinutos = 15;
    private const int MargenPasadoMinutos = 5;

    private static readonly Dictionary<string, string[]> TransicionesValidas = new()
    {
        ["Programada"] = new[] { "Confirmada", "Atendida", "Cancelada", "NoAsistio" },
        ["Confirmada"] = new[] { "Atendida", "Cancelada", "NoAsistio" },
        ["Atendida"] = Array.Empty<string>(),
        ["Cancelada"] = Array.Empty<string>(),
        ["NoAsistio"] = Array.Empty<string>()
    };

    private readonly ClinicaDentalDbContext _db;

    public CitaService(ClinicaDentalDbContext db)
    {
        _db = db;
    }


    public async Task<List<EstadoCitaDto>> ObtenerEstadosAsync()
    {
        return await _db.EstadosCita
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Select(e => new EstadoCitaDto { Id = e.Id, Nombre = e.Nombre })
            .ToListAsync();
    }

    public async Task<PagedResultDto<CitaDto>> ListarAsync(CitaFiltroDto filtro)
    {
        var query = _db.Citas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .Include(c => c.EstadoCita)
            .AsQueryable();

        if (filtro.Desde.HasValue)
            query = query.Where(c => c.FechaHoraInicio >= filtro.Desde.Value.Date);

        if (filtro.Hasta.HasValue)
        {
            var hasta = filtro.Hasta.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(c => c.FechaHoraInicio <= hasta);
        }

        if (filtro.PacienteId.HasValue)
            query = query.Where(c => c.PacienteId == filtro.PacienteId.Value);

        if (filtro.OdontologoId.HasValue)
            query = query.Where(c => c.OdontologoId == filtro.OdontologoId.Value);

        if (filtro.EstadoCitaId.HasValue)
            query = query.Where(c => c.EstadoCitaId == filtro.EstadoCitaId.Value);

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(c =>
                (c.Paciente.Nombres + " " + c.Paciente.Apellidos).Contains(texto) ||
                (c.Motivo != null && c.Motivo.Contains(texto)));
        }

        query = query.OrderBy(c => c.FechaHoraInicio);

        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch { < 1 => 20, > 100 => 100, _ => filtro.Tamano };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(c => Mapear(c))
            .ToListAsync();

        return new PagedResultDto<CitaDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }

    public async Task<List<CitaDto>> ObtenerHoyAsync()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);

        return await _db.Citas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .Include(c => c.EstadoCita)
            .Where(c => c.FechaHoraInicio >= hoy && c.FechaHoraInicio < manana)
            .OrderBy(c => c.FechaHoraInicio)
            .Select(c => Mapear(c))
            .ToListAsync();
    }


    public async Task<CitaDto?> ObtenerAsync(int id)
    {
        var cita = await _db.Citas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .Include(c => c.EstadoCita)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cita == null ? null : Mapear(cita);
    }

    //Crear
    public async Task<(CitaDto? cita, string? error)> CrearAsync(CitaCreateDto dto)
    {
        // Validaciones
        if (dto.FechaHoraFin <= dto.FechaHoraInicio)
            return (null, "La fecha de fin debe ser posterior a la de inicio.");

        var duracion = (dto.FechaHoraFin - dto.FechaHoraInicio).TotalMinutes;
        if (duracion < DuracionMinimaMinutos)
            return (null, $"La duración mínima de una cita es {DuracionMinimaMinutos} minutos.");

        if (dto.FechaHoraInicio < DateTime.Now.AddMinutes(-MargenPasadoMinutos))
            return (null, "No se pueden crear citas con fecha de inicio en el pasado.");

        // paciente
        var paciente = await _db.Pacientes
            .FirstOrDefaultAsync(p => p.Id == dto.PacienteId);
        if (paciente == null)
            return (null, "El paciente indicado no existe.");
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.");

        // odontólogo
        var odontologo = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == dto.OdontologoId);
        if (odontologo == null)
            return (null, "El odontólogo indicado no existe.");
        if (!odontologo.Activo)
            return (null, "El odontólogo está inactivo.");
        if (odontologo.Rol.Nombre is not ("Odontologo" or "Administrador"))
            return (null, "El usuario indicado no tiene rol de Odontólogo.");

        // solapamiento
        var haySolapamiento = await HaySolapamientoAsync(
            dto.OdontologoId, dto.FechaHoraInicio, dto.FechaHoraFin, excluirCitaId: null);
        if (haySolapamiento)
            return (null, "El odontólogo ya tiene otra cita en ese horario.");


        var estadoProgramada = await _db.EstadosCita
            .FirstOrDefaultAsync(e => e.Nombre == "Programada");
        if (estadoProgramada == null)
            return (null, "No existe el estado 'Programada' en el catálogo.");

        var cita = new Cita
        {
            PacienteId = dto.PacienteId,
            OdontologoId = dto.OdontologoId,
            FechaHoraInicio = dto.FechaHoraInicio,
            FechaHoraFin = dto.FechaHoraFin,
            Motivo = dto.Motivo?.Trim(),
            EstadoCitaId = estadoProgramada.Id,
            Observaciones = dto.Observaciones?.Trim(),
            FechaCreacion = DateTime.Now
        };

        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(cita.Id), null);
    }

    //Actualizar
    public async Task<(CitaDto? cita, string? error, bool notFound)> ActualizarAsync(int id, CitaUpdateDto dto)
    {
        var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null)
            return (null, null, true);


        var estadoActual = await _db.EstadosCita
            .FirstOrDefaultAsync(e => e.Id == cita.EstadoCitaId);
        if (estadoActual != null &&
            estadoActual.Nombre is "Atendida" or "Cancelada" or "NoAsistio")
        {
            return (null, $"No se puede editar una cita en estado '{estadoActual.Nombre}'.", false);
        }

        if (dto.FechaHoraFin <= dto.FechaHoraInicio)
            return (null, "La fecha de fin debe ser posterior a la de inicio.", false);

        var duracion = (dto.FechaHoraFin - dto.FechaHoraInicio).TotalMinutes;
        if (duracion < DuracionMinimaMinutos)
            return (null, $"La duración mínima de una cita es {DuracionMinimaMinutos} minutos.", false);

        // paciente
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == dto.PacienteId);
        if (paciente == null)
            return (null, "El paciente indicado no existe.", false);
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.", false);

        // odontólogo
        var odontologo = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == dto.OdontologoId);
        if (odontologo == null)
            return (null, "El odontólogo indicado no existe.", false);
        if (!odontologo.Activo)
            return (null, "El odontólogo está inactivo.", false);
        if (odontologo.Rol.Nombre is not ("Odontologo" or "Administrador"))
            return (null, "El usuario indicado no tiene rol de Odontólogo.", false);

        // solapamiento
        var haySolapamiento = await HaySolapamientoAsync(
            dto.OdontologoId, dto.FechaHoraInicio, dto.FechaHoraFin, excluirCitaId: id);
        if (haySolapamiento)
            return (null, "El odontólogo ya tiene otra cita en ese horario.", false);

        cita.PacienteId = dto.PacienteId;
        cita.OdontologoId = dto.OdontologoId;
        cita.FechaHoraInicio = dto.FechaHoraInicio;
        cita.FechaHoraFin = dto.FechaHoraFin;
        cita.Motivo = dto.Motivo?.Trim();
        cita.Observaciones = dto.Observaciones?.Trim();

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(cita.Id), null, false);
    }

    //Estado Cambiado
    public async Task<(CitaDto? cita, string? error, bool notFound)> CambiarEstadoAsync(int id, CambiarEstadoCitaDto dto)
    {
        var cita = await _db.Citas
            .Include(c => c.EstadoCita)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cita == null)
            return (null, null, true);

        var nuevoEstado = await _db.EstadosCita
            .FirstOrDefaultAsync(e => e.Id == dto.EstadoCitaId);

        if (nuevoEstado == null)
            return (null, "El estado indicado no existe.", false);

        // Mismo estado
        if (nuevoEstado.Id == cita.EstadoCitaId)
            return (await ObtenerAsync(cita.Id), null, false);

        // Validar
        if (!TransicionesValidas.TryGetValue(cita.EstadoCita.Nombre, out var permitidos))
            return (null, $"Estado actual desconocido: '{cita.EstadoCita.Nombre}'.", false);

        if (!permitidos.Contains(nuevoEstado.Nombre))
            return (null, $"No se puede pasar de '{cita.EstadoCita.Nombre}' a '{nuevoEstado.Nombre}'.", false);

        cita.EstadoCitaId = nuevoEstado.Id;
        if (!string.IsNullOrWhiteSpace(dto.Observaciones))
            cita.Observaciones = dto.Observaciones.Trim();

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(cita.Id), null, false);
    }

    
    private async Task<bool> HaySolapamientoAsync(
        int odontologoId, DateTime inicio, DateTime fin, int? excluirCitaId)
    {
        var query = _db.Citas
            .Where(c => c.OdontologoId == odontologoId)
            .Where(c => c.FechaHoraInicio < fin && c.FechaHoraFin > inicio);

        if (excluirCitaId.HasValue)
            query = query.Where(c => c.Id != excluirCitaId.Value);

        return await query.AnyAsync();
    }

    private static CitaDto Mapear(Cita c) => new()
    {
        Id = c.Id,
        PacienteId = c.PacienteId,
        PacienteNombre = $"{c.Paciente.Nombres} {c.Paciente.Apellidos}".Trim(),
        OdontologoId = c.OdontologoId,
        OdontologoNombre = c.Odontologo.NombreCompleto,
        FechaHoraInicio = c.FechaHoraInicio,
        FechaHoraFin = c.FechaHoraFin,
        DuracionMinutos = (int)Math.Round((c.FechaHoraFin - c.FechaHoraInicio).TotalMinutes),
        Motivo = c.Motivo,
        EstadoCitaId = c.EstadoCitaId,
        EstadoCitaNombre = c.EstadoCita.Nombre,
        Observaciones = c.Observaciones,
        FechaCreacion = c.FechaCreacion
    };
}