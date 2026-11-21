using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Consultas;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class ConsultaService
{
    private readonly ClinicaDentalDbContext _db;

    public ConsultaService(ClinicaDentalDbContext db)
    {
        _db = db;
    }


    public async Task<PagedResultDto<ConsultaDto>> ListarAsync(ConsultaFiltroDto filtro)
    {
        var query = _db.Consultas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .Include(c => c.Cita)
            .AsQueryable();

        if (filtro.PacienteId.HasValue)
            query = query.Where(c => c.PacienteId == filtro.PacienteId.Value);

        if (filtro.OdontologoId.HasValue)
            query = query.Where(c => c.OdontologoId == filtro.OdontologoId.Value);

        if (filtro.Desde.HasValue)
            query = query.Where(c => c.Fecha >= filtro.Desde.Value.Date);

        if (filtro.Hasta.HasValue)
        {
            var hasta = filtro.Hasta.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(c => c.Fecha <= hasta);
        }

        if (filtro.ConCita.HasValue)
        {
            query = filtro.ConCita.Value
                ? query.Where(c => c.CitaId != null)
                : query.Where(c => c.CitaId == null);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(c =>
                c.MotivoConsulta.Contains(texto) ||
                (c.Diagnostico != null && c.Diagnostico.Contains(texto)) ||
                (c.Observaciones != null && c.Observaciones.Contains(texto)));
        }

        query = query.OrderByDescending(c => c.Fecha);

        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch { < 1 => 20, > 100 => 100, _ => filtro.Tamano };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(c => Mapear(c))
            .ToListAsync();

        return new PagedResultDto<ConsultaDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }

    //Historial
    public async Task<(List<ConsultaDto>? consultas, bool notFound)> ObtenerPorPacienteAsync(int pacienteId)
    {
        var existe = await _db.Pacientes.AnyAsync(p => p.Id == pacienteId);
        if (!existe)
            return (null, true);

        var lista = await _db.Consultas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .Include(c => c.Cita)
            .Where(c => c.PacienteId == pacienteId)
            .OrderByDescending(c => c.Fecha)
            .Select(c => Mapear(c))
            .ToListAsync();

        return (lista, false);
    }


    public async Task<ConsultaDto?> ObtenerAsync(int id)
    {
        var c = await _db.Consultas
            .AsNoTracking()
            .Include(x => x.Paciente)
            .Include(x => x.Odontologo)
            .Include(x => x.Cita)
            .FirstOrDefaultAsync(x => x.Id == id);

        return c == null ? null : Mapear(c);
    }

    // Crear
    public async Task<(ConsultaDto? consulta, string? error)> CrearAsync(ConsultaCreateDto dto)
    {
        // Validar paciente
        var paciente = await _db.Pacientes
            .FirstOrDefaultAsync(p => p.Id == dto.PacienteId);
        if (paciente == null)
            return (null, "El paciente indicado no existe.");
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.");

        // Validar odontólogo
        var odontologo = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == dto.OdontologoId);
        if (odontologo == null)
            return (null, "El odontólogo indicado no existe.");
        if (!odontologo.Activo)
            return (null, "El odontólogo está inactivo.");
        if (odontologo.Rol.Nombre is not ("Odontologo" or "Administrador"))
            return (null, "El usuario indicado no tiene rol de Odontólogo.");

        // Validar cita (si viene)
        Cita? cita = null;
        if (dto.CitaId.HasValue)
        {
            cita = await _db.Citas
                .Include(c => c.EstadoCita)
                .FirstOrDefaultAsync(c => c.Id == dto.CitaId.Value);

            if (cita == null)
                return (null, "La cita indicada no existe.");

            if (cita.PacienteId != dto.PacienteId)
                return (null, "La cita no pertenece al paciente indicado.");

            if (cita.EstadoCita.Nombre is "Cancelada" or "NoAsistio")
                return (null, $"No se puede registrar una consulta sobre una cita en estado '{cita.EstadoCita.Nombre}'.");

            // No permitir dos consultas sobre la misma cita
            var yaTieneConsulta = await _db.Consultas
                .AnyAsync(c => c.CitaId == cita.Id);
            if (yaTieneConsulta)
                return (null, "Ya existe una consulta registrada para esa cita.");
        }

        var consulta = new Consulta
        {
            PacienteId = dto.PacienteId,
            CitaId = dto.CitaId,
            OdontologoId = dto.OdontologoId,
            Fecha = dto.Fecha ?? DateTime.Now,
            MotivoConsulta = dto.MotivoConsulta.Trim(),
            Diagnostico = dto.Diagnostico?.Trim(),
            ProcedimientosRealizados = dto.ProcedimientosRealizados?.Trim(),
            Recomendaciones = dto.Recomendaciones?.Trim(),
            Medicamentos = dto.Medicamentos?.Trim(),
            Observaciones = dto.Observaciones?.Trim()
        };

        _db.Consultas.Add(consulta);

        // si viene de una cita Programada o Confirmada, se marca Atendida.
        if (cita != null && cita.EstadoCita.Nombre is "Programada" or "Confirmada")
        {
            var estadoAtendida = await _db.EstadosCita
                .FirstOrDefaultAsync(e => e.Nombre == "Atendida");
            if (estadoAtendida != null)
                cita.EstadoCitaId = estadoAtendida.Id;
        }

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(consulta.Id), null);
    }

    // Actualizar
    public async Task<(ConsultaDto? consulta, string? error, bool notFound)> ActualizarAsync(int id, ConsultaUpdateDto dto)
    {
        var consulta = await _db.Consultas.FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return (null, null, true);

        // Validar odontólogo
        var odontologo = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == dto.OdontologoId);
        if (odontologo == null)
            return (null, "El odontólogo indicado no existe.", false);
        if (!odontologo.Activo)
            return (null, "El odontólogo está inactivo.", false);
        if (odontologo.Rol.Nombre is not ("Odontologo" or "Administrador"))
            return (null, "El usuario indicado no tiene rol de Odontólogo.", false);

        consulta.OdontologoId = dto.OdontologoId;
        if (dto.Fecha.HasValue)
            consulta.Fecha = dto.Fecha.Value;
        consulta.MotivoConsulta = dto.MotivoConsulta.Trim();
        consulta.Diagnostico = dto.Diagnostico?.Trim();
        consulta.ProcedimientosRealizados = dto.ProcedimientosRealizados?.Trim();
        consulta.Recomendaciones = dto.Recomendaciones?.Trim();
        consulta.Medicamentos = dto.Medicamentos?.Trim();
        consulta.Observaciones = dto.Observaciones?.Trim();

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(consulta.Id), null, false);
    }


    private static ConsultaDto Mapear(Consulta c) => new()
    {
        Id = c.Id,
        PacienteId = c.PacienteId,
        PacienteNombre = $"{c.Paciente.Nombres} {c.Paciente.Apellidos}".Trim(),
        CitaId = c.CitaId,
        CitaFechaHora = c.Cita?.FechaHoraInicio,
        OdontologoId = c.OdontologoId,
        OdontologoNombre = c.Odontologo.NombreCompleto,
        Fecha = c.Fecha,
        MotivoConsulta = c.MotivoConsulta,
        Diagnostico = c.Diagnostico,
        ProcedimientosRealizados = c.ProcedimientosRealizados,
        Recomendaciones = c.Recomendaciones,
        Medicamentos = c.Medicamentos,
        Observaciones = c.Observaciones
    };
}