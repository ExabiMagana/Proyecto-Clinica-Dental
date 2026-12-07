using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Reportes;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class ReporteService
{
    private static readonly TimeSpan RangoMaximo = TimeSpan.FromDays(365 * 5);

    private readonly ClinicaDentalDbContext _db;

    public ReporteService(ClinicaDentalDbContext db)
    {
        _db = db;
    }

    private IQueryable<Cita> CitasDel(int? id) =>
        id is int odontologoId ? _db.Citas.Where(c => c.OdontologoId == odontologoId) : _db.Citas;

    private IQueryable<Consulta> ConsultasDel(int? id) =>
        id is int odontologoId ? _db.Consultas.Where(c => c.OdontologoId == odontologoId) : _db.Consultas;

    private IQueryable<Tratamiento> TratamientosDel(int? id) =>
        id is int odontologoId
            ? _db.Tratamientos.Where(t => t.Consulta != null && t.Consulta.OdontologoId == odontologoId)
            : _db.Tratamientos;

    private IQueryable<Paciente> PacientesDel(int? id) =>
        id is int odontologoId
            ? _db.Pacientes.Where(p => p.Citas.Any(c => c.OdontologoId == odontologoId) ||
                p.Consultas.Any(c => c.OdontologoId == odontologoId))
            : _db.Pacientes;

    private IQueryable<Archivo> ArchivosDel(int? id) =>
        id is int odontologoId
            ? _db.Archivos.Where(a => a.UsuarioSubidaId == odontologoId ||
                (a.Consulta != null && a.Consulta.OdontologoId == odontologoId))
            : _db.Archivos;

    // Para dashboard
    public async Task<ResumenDashboardDto> ObtenerResumenAsync(int? odontologoId = null)
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicioMesSiguiente = inicioMes.AddMonths(1);

        var dto = new ResumenDashboardDto
        {
            PacientesActivos = await PacientesDel(odontologoId).CountAsync(p => p.Activo),
            PacientesNuevosMes = await PacientesDel(odontologoId)
                .CountAsync(p => p.FechaCreacion >= inicioMes && p.FechaCreacion < inicioMesSiguiente),

            CitasHoy = await CitasDel(odontologoId)
                .CountAsync(c => c.FechaHoraInicio >= hoy && c.FechaHoraInicio < manana),

            CitasPendientesHoy = await CitasDel(odontologoId)
                .Where(c => c.FechaHoraInicio >= hoy && c.FechaHoraInicio < manana)
                .CountAsync(c => c.EstadoCita.Nombre == "Programada" ||
                                 c.EstadoCita.Nombre == "Confirmada"),

            ConsultasMes = await ConsultasDel(odontologoId)
                .CountAsync(c => c.Fecha >= inicioMes && c.Fecha < inicioMesSiguiente),

            TratamientosPendientes = await TratamientosDel(odontologoId)
                .CountAsync(t => t.EstadoTratamiento.Nombre == "Pendiente"),

            TratamientosEnProceso = await TratamientosDel(odontologoId)
                .CountAsync(t => t.EstadoTratamiento.Nombre == "EnProceso"),

            ArchivosSubidosMes = await ArchivosDel(odontologoId)
                .CountAsync(a => a.FechaSubida >= inicioMes && a.FechaSubida < inicioMesSiguiente)
        };

        return dto;
    }

    // Citas en periodo de tiempo
    public async Task<CitasPorPeriodoDto> ObtenerCitasPorPeriodoAsync(DateTime desde, DateTime hasta, int? odontologoId = null)
    {
        // Total
        var total = await CitasDel(odontologoId)
            .CountAsync(c => c.FechaHoraInicio >= desde && c.FechaHoraInicio <= hasta);

        // Por mes
        var porMesRaw = await CitasDel(odontologoId)
            .Where(c => c.FechaHoraInicio >= desde && c.FechaHoraInicio <= hasta)
            .GroupBy(c => new { c.FechaHoraInicio.Year, c.FechaHoraInicio.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total = g.Count()
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        var porMes = porMesRaw
            .Select(x => new CitasPorMesDto
            {
                Anio = x.Year,
                Mes = x.Month,
                Etiqueta = $"{x.Year:D4}-{x.Month:D2}",
                Total = x.Total
            })
            .ToList();

        // Por estado
        var porEstado = await CitasDel(odontologoId)
            .Where(c => c.FechaHoraInicio >= desde && c.FechaHoraInicio <= hasta)
            .GroupBy(c => c.EstadoCita.Nombre)
            .Select(g => new ConteoPorEstadoDto
            {
                Estado = g.Key,
                Total = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return new CitasPorPeriodoDto
        {
            Desde = desde,
            Hasta = hasta,
            Total = total,
            PorMes = porMes,
            PorEstado = porEstado
        };
    }

    // Consultas en periodo de tiempo
    public async Task<ConsultasPorPeriodoDto> ObtenerConsultasPorPeriodoAsync(DateTime desde, DateTime hasta, int? odontologoId = null)
    {
        var total = await ConsultasDel(odontologoId)
            .CountAsync(c => c.Fecha >= desde && c.Fecha <= hasta);

        var porMesRaw = await ConsultasDel(odontologoId)
            .Where(c => c.Fecha >= desde && c.Fecha <= hasta)
            .GroupBy(c => new { c.Fecha.Year, c.Fecha.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total = g.Count()
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        var porMes = porMesRaw
            .Select(x => new ConsultasPorMesDto
            {
                Anio = x.Year,
                Mes = x.Month,
                Etiqueta = $"{x.Year:D4}-{x.Month:D2}",
                Total = x.Total
            })
            .ToList();

        return new ConsultasPorPeriodoDto
        {
            Desde = desde,
            Hasta = hasta,
            Total = total,
            PorMes = porMes
        };
    }

    // Tratamientos por estado
    public async Task<TratamientosPorEstadoDto> ObtenerTratamientosPorEstadoAsync(int? odontologoId = null)
    {
        var conteos = await TratamientosDel(odontologoId)
            .GroupBy(t => t.EstadoTratamiento.Nombre)
            .Select(g => new { Estado = g.Key, Total = g.Count() })
            .ToListAsync();

        // Todos con almenos 0
        var todosLosEstados = await _db.EstadosTratamiento
            .AsNoTracking()
            .Select(e => e.Nombre)
            .ToListAsync();

        var dic = conteos.ToDictionary(x => x.Estado, x => x.Total);
        var total = conteos.Sum(x => x.Total);

        var lista = todosLosEstados
            .Select(nombre =>
            {
                var cant = dic.TryGetValue(nombre, out var t) ? t : 0;
                return new ConteoPorEstadoTratamientoDto
                {
                    Estado = nombre,
                    Total = cant,
                    Porcentaje = (decimal)(total == 0 ? 0 : Math.Round(cant * 100.0 / total, 2))
                };
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        return new TratamientosPorEstadoDto
        {
            Estados = lista,
            Total = total
        };
    }

    // Ranking de tratamientos por tipo
    public async Task<TratamientosPorTipoDto> ObtenerTratamientosPorTipoAsync(DateTime desde, DateTime hasta, int limite, int? odontologoId = null)
    {
        if (limite < 1) limite = 10;
        if (limite > 50) limite = 50;

        var agrupado = await TratamientosDel(odontologoId)
            .Where(t => t.FechaInicio >= desde && t.FechaInicio <= hasta)
            .GroupBy(t => new { t.TipoTratamientoId, t.TipoTratamiento.Nombre })
            .Select(g => new ConteoPorTipoDto
            {
                TipoTratamientoId = g.Key.TipoTratamientoId,
                Tipo = g.Key.Nombre,
                Total = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .Take(limite)
            .ToListAsync();

        var total = await TratamientosDel(odontologoId)
            .CountAsync(t => t.FechaInicio >= desde && t.FechaInicio <= hasta);

        return new TratamientosPorTipoDto
        {
            Desde = desde,
            Hasta = hasta,
            Total = total,
            Tipos = agrupado
        };
    }

    // Conteo de Pacientes nuevo, por año
    public async Task<PacientesNuevosPorMesDto> ObtenerPacientesNuevosPorMesAsync(int anio, int? odontologoId = null)
    {
        var inicio = new DateTime(anio, 1, 1);
        var fin = inicio.AddYears(1);

        var porMesRaw = await PacientesDel(odontologoId)
            .Where(p => p.FechaCreacion >= inicio && p.FechaCreacion < fin)
            .GroupBy(p => p.FechaCreacion.Month)
            .Select(g => new { Mes = g.Key, Total = g.Count() })
            .ToListAsync();

        var dic = porMesRaw.ToDictionary(x => x.Mes, x => x.Total);
        var total = porMesRaw.Sum(x => x.Total);

        var lista = Enumerable.Range(1, 12)
            .Select(mes => new PacientesPorMesDto
            {
                Mes = mes,
                Etiqueta = $"{anio:D4}-{mes:D2}",
                Total = dic.TryGetValue(mes, out var t) ? t : 0
            })
            .ToList();

        return new PacientesNuevosPorMesDto
        {
            Anio = anio,
            Total = total,
            PorMes = lista
        };
    }

    // Actividad de los odontologos
    public async Task<ActividadOdontologosDto> ObtenerActividadOdontologosAsync(DateTime desde, DateTime hasta, int? odontologoId = null)
    {
        // Traemos todos los usuarios con rol Odontologo o Administrador activos
        var odontologos = await _db.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .Where(u => u.Activo && (u.Rol.Nombre == "Odontologo" || u.Rol.Nombre == "Administrador"))
            .Where(u => odontologoId == null || u.Id == odontologoId)
            .Select(u => new { u.Id, u.NombreCompleto })
            .ToListAsync();

        // Citas agrupadas por odontólogo y estado
        var citas = await CitasDel(odontologoId)
            .Where(c => c.FechaHoraInicio >= desde && c.FechaHoraInicio <= hasta)
            .GroupBy(c => new { c.OdontologoId, c.EstadoCita.Nombre })
            .Select(g => new
            {
                g.Key.OdontologoId,
                Estado = g.Key.Nombre,
                Total = g.Count()
            })
            .ToListAsync();

        // Consultas por odontólogo
        var consultas = await ConsultasDel(odontologoId)
            .Where(c => c.Fecha >= desde && c.Fecha <= hasta)
            .GroupBy(c => c.OdontologoId)
            .Select(g => new { OdontologoId = g.Key, Total = g.Count() })
            .ToListAsync();

        // Tratamientos iniciados por odontólogo (por medio de una consulta)
        var tratamientos = await TratamientosDel(odontologoId)
            .Where(t => t.FechaInicio >= desde && t.FechaInicio <= hasta && t.ConsultaId != null)
            .GroupBy(t => t.Consulta!.OdontologoId)
            .Select(g => new { OdontologoId = g.Key, Total = g.Count() })
            .ToListAsync();

        var resultado = odontologos.Select(o =>
        {
            var citasOd = citas.Where(c => c.OdontologoId == o.Id).ToList();
            return new ActividadOdontologoDto
            {
                UsuarioId = o.Id,
                Nombre = o.NombreCompleto,
                CitasAtendidas = citasOd.Where(c => c.Estado == "Atendida").Sum(c => c.Total),
                CitasCanceladas = citasOd.Where(c => c.Estado == "Cancelada").Sum(c => c.Total),
                CitasNoAsistio = citasOd.Where(c => c.Estado == "NoAsistio").Sum(c => c.Total),
                ConsultasRealizadas = consultas.FirstOrDefault(c => c.OdontologoId == o.Id)?.Total ?? 0,
                TratamientosIniciados = tratamientos.FirstOrDefault(t => t.OdontologoId == o.Id)?.Total ?? 0
            };
        })
        .OrderByDescending(x => x.ConsultasRealizadas)
        .ThenByDescending(x => x.CitasAtendidas)
        .ToList();

        return new ActividadOdontologosDto
        {
            Desde = desde,
            Hasta = hasta,
            Odontologos = resultado
        };
    }


    public static (DateTime desde, DateTime hasta, string? error) ResolverRango(
        DateTime? desde, DateTime? hasta, int diasPorDefecto = 30)
    {
        var d = desde?.Date ?? DateTime.Today.AddDays(-diasPorDefecto);
        var h = hasta?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);

        if (d > h)
            return (default, default, "'Desde' no puede ser posterior a 'Hasta'.");

        if ((h - d) > RangoMaximo)
            return (default, default, "El rango no puede exceder 5 años.");

        return (d, h, null);
    }
}
