using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Odontograma;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class OdontogramaService
{
    private static readonly HashSet<string> DientesValidos = new()
    {
        "11","12","13","14","15","16","17","18",
        "21","22","23","24","25","26","27","28",
        "31","32","33","34","35","36","37","38",
        "41","42","43","44","45","46","47","48"
    };
    private static readonly HashSet<string> DientesTemporales = Enumerable.Range(5, 4)
        .SelectMany(cuadrante => Enumerable.Range(1, 5).Select(posicion => $"{cuadrante}{posicion}")).ToHashSet();

    private const int EstadoSanoId = 1;

    private readonly ClinicaDentalDbContext _db;

    public OdontogramaService(ClinicaDentalDbContext db)
    {
        _db = db;
    }

    // Estados
    public async Task<List<EstadoDentalDto>> ObtenerEstadosAsync()
    {
        return await _db.EstadosDentales
            .AsNoTracking()
            .Where(e => e.Activo)
            .OrderBy(e => e.Id)
            .Select(e => new EstadoDentalDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Color = e.Color
            })
            .ToListAsync();
    }

    // Obtener odonotograma
    public async Task<(OdontogramaDto? odontograma, bool notFound, string? error)> ObtenerActualAsync(int pacienteId)
    {
        var paciente = await _db.Pacientes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == pacienteId);

        if (paciente == null)
            return (null, true, null);

        var actual = await _db.Odontogramas
            .Include(o => o.Odontologo)
            .Include(o => o.Detalles).ThenInclude(d => d.EstadoDental)
            .FirstOrDefaultAsync(o => o.PacienteId == pacienteId && o.EsActual);

        if (actual == null)
        {
            // "Sano"
            var admin = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Activo &&
                    (u.Rol.Nombre == "Odontologo" || u.Rol.Nombre == "Administrador"));

            if (admin == null)
                return (null, false, "No hay usuarios activos con rol Odontólogo o Administrador.");

            actual = new Odontograma
            {
                PacienteId = pacienteId,
                OdontologoId = admin.Id,
                Fecha = DateTime.Now,
                EsActual = true,
                Observaciones = "Versión inicial generada automáticamente."
            };

            var denticionInicial = PacienteService.CalcularEdad(paciente.FechaNacimiento) < 18 ? DientesTemporales : DientesValidos;
            foreach (var numero in denticionInicial)
            {
                actual.Detalles.Add(new OdontogramaDetalle
                {
                    NumeroDiente = numero,
                    EstadoDentalId = EstadoSanoId
                });
            }

            _db.Odontogramas.Add(actual);
            await _db.SaveChangesAsync();

            // Recargar
            actual = await _db.Odontogramas
                .Include(o => o.Odontologo)
                .Include(o => o.Detalles).ThenInclude(d => d.EstadoDental)
                .FirstAsync(o => o.Id == actual.Id);
        }

        return (Mapear(actual, paciente), false, null);
    }

   
    public async Task<OdontogramaDto?> ObtenerVersionAsync(int versionId)
    {
        var o = await _db.Odontogramas
            .AsNoTracking()
            .Include(x => x.Paciente)
            .Include(x => x.Odontologo)
            .Include(x => x.Detalles).ThenInclude(d => d.EstadoDental)
            .FirstOrDefaultAsync(x => x.Id == versionId);

        return o == null ? null : Mapear(o, o.Paciente);
    }

    // Versiones
    public async Task<(List<OdontogramaVersionResumenDto>? versiones, bool notFound)> ObtenerHistorialAsync(int pacienteId)
    {
        var existe = await _db.Pacientes.AnyAsync(p => p.Id == pacienteId);
        if (!existe)
            return (null, true);

        var versiones = await _db.Odontogramas
            .AsNoTracking()
            .Include(o => o.Odontologo)
            .Where(o => o.PacienteId == pacienteId)
            .OrderByDescending(o => o.Fecha)
            .Select(o => new OdontogramaVersionResumenDto
            {
                Id = o.Id,
                Fecha = o.Fecha,
                EsActual = o.EsActual,
                OdontologoNombre = o.Odontologo.NombreCompleto,
                Observaciones = o.Observaciones,
                TotalDientesRegistrados = o.Detalles.Count
            })
            .ToListAsync();

        return (versiones, false);
    }

    // Guardar nueva version
    public async Task<(OdontogramaDto? odontograma, string? error, bool notFound)> GuardarNuevaVersionAsync(
        int pacienteId, OdontogramaUpdateDto dto)
    {
        // Validar paciente
        var paciente = await _db.Pacientes
            .FirstOrDefaultAsync(p => p.Id == pacienteId);
        if (paciente == null)
            return (null, null, true);
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.", false);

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

        // Validar dientes
        if (dto.Dientes == null || dto.Dientes.Count == 0)
            return (null, "Debe enviar al menos un diente.", false);

        var temporal = dto.Dientes.Any(d => DientesTemporales.Contains(d.NumeroDiente));
        if (temporal && PacienteService.CalcularEdad(paciente.FechaNacimiento) >= 18)
            return (null, "Solo se puede registrar una versión de dentición temporal para un menor de 18 años.", false);
        var denticion = temporal ? DientesTemporales : DientesValidos;
        var numerosEnviados = new HashSet<string>();
        foreach (var d in dto.Dientes)
        {
            if (!denticion.Contains(d.NumeroDiente))
                return (null, $"El diente '{d.NumeroDiente}' no corresponde a la dentición de esta versión.", false);

            if (!numerosEnviados.Add(d.NumeroDiente))
                return (null, $"Diente duplicado en el envío: '{d.NumeroDiente}'.", false);
        }

        // Validar estados
        var estadoIds = dto.Dientes.Select(d => d.EstadoDentalId).Distinct().ToList();
        var estadosValidos = await _db.EstadosDentales
            .Where(e => estadoIds.Contains(e.Id) && e.Activo)
            .Select(e => e.Id)
            .ToListAsync();

        foreach (var d in dto.Dientes)
        {
            if (!estadosValidos.Contains(d.EstadoDentalId))
                return (null, $"El estado dental con Id {d.EstadoDentalId} no existe o está inactivo.", false);
        }

        // Cambiar actual a la nueva
        using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        try
        {
            // todas como no-actuales
            var versionesActuales = await _db.Odontogramas
                .Include(o => o.Detalles)
                .Where(o => o.PacienteId == pacienteId && o.EsActual)
                .ToListAsync();

            if (temporal && versionesActuales.Any(o => o.Detalles.Any(d => DientesValidos.Contains(d.NumeroDiente))))
                return (null, "Una dentición permanente no puede volver a temporal.", false);

            foreach (var v in versionesActuales)
                v.EsActual = false;

            // Crear nueva versión
            var nueva = new Odontograma
            {
                PacienteId = pacienteId,
                OdontologoId = dto.OdontologoId,
                Fecha = DateTime.Now,
                EsActual = true,
                Observaciones = dto.Observaciones?.Trim()
            };

            
            var enviados = dto.Dientes.ToDictionary(
                d => d.NumeroDiente,
                d => new { d.EstadoDentalId, d.Observacion });

            // Insertar los dientes los enviados con su estado, el resto como "Sano"
            foreach (var numero in denticion)
            {
                if (enviados.TryGetValue(numero, out var item))
                {
                    nueva.Detalles.Add(new OdontogramaDetalle
                    {
                        NumeroDiente = numero,
                        EstadoDentalId = item.EstadoDentalId,
                        Observacion = item.Observacion?.Trim()
                    });
                }
                else
                {
                    nueva.Detalles.Add(new OdontogramaDetalle
                    {
                        NumeroDiente = numero,
                        EstadoDentalId = EstadoSanoId
                    });
                }
            }

            _db.Odontogramas.Add(nueva);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            // Recargar
            var recargado = await _db.Odontogramas
                .AsNoTracking()
                .Include(o => o.Odontologo)
                .Include(o => o.Detalles).ThenInclude(d => d.EstadoDental)
                .FirstAsync(o => o.Id == nueva.Id);

            return (Mapear(recargado, paciente), null, false);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (null, $"Error al guardar el odontograma: {ex.Message}", false);
        }
    }

    public async Task<(OdontogramaComparacionDto? comparacion, string? error)> CompararAsync(int versionAId, int versionBId, int? pacienteId = null)
    {
        if (versionAId == versionBId)
            return (null, "Las versiones a comparar deben ser diferentes.");

        var versionA = await _db.Odontogramas
            .AsNoTracking()
            .Include(o => o.Detalles).ThenInclude(d => d.EstadoDental)
            .FirstOrDefaultAsync(o => o.Id == versionAId);

        var versionB = await _db.Odontogramas
            .AsNoTracking()
            .Include(o => o.Detalles).ThenInclude(d => d.EstadoDental)
            .FirstOrDefaultAsync(o => o.Id == versionBId);

        if (versionA == null)
            return (null, $"No existe la versión con Id {versionAId}.");
        if (versionB == null)
            return (null, $"No existe la versión con Id {versionBId}.");

        if (versionA.PacienteId != versionB.PacienteId)
            return (null, "Las versiones pertenecen a pacientes distintos.");

        if (pacienteId.HasValue && versionA.PacienteId != pacienteId.Value)
            return (null, "Las versiones deben pertenecer al paciente seleccionado.");

        var dictA = versionA.Detalles.ToDictionary(d => d.NumeroDiente);
        var dictB = versionB.Detalles.ToDictionary(d => d.NumeroDiente);

        var cambios = new List<CambioDienteDto>();

        foreach (var numero in dictA.Keys.Union(dictB.Keys).OrderBy(n => n))
        {
            dictA.TryGetValue(numero, out var dA);
            dictB.TryGetValue(numero, out var dB);

            var estadoA = dA?.EstadoDental?.Nombre ?? "Sin registro";
            var estadoB = dB?.EstadoDental?.Nombre ?? "Sin registro";

            if (dA?.EstadoDentalId != dB?.EstadoDentalId || dA?.Observacion != dB?.Observacion)
            {
                cambios.Add(new CambioDienteDto
                {
                    NumeroDiente = numero,
                    EstadoAnterior = estadoA,
                    EstadoNuevo = estadoB,
                    ObservacionAnterior = dA?.Observacion,
                    ObservacionNueva = dB?.Observacion
                });
            }
        }

        return (new OdontogramaComparacionDto
        {
            PacienteId = versionA.PacienteId,
            MismaDenticion = dictA.Keys.Any(DientesTemporales.Contains) == dictB.Keys.Any(DientesTemporales.Contains),
            VersionAId = versionA.Id,
            VersionAFecha = versionA.Fecha,
            VersionAObservaciones = versionA.Observaciones,
            VersionBId = versionB.Id,
            VersionBFecha = versionB.Fecha,
            VersionBObservaciones = versionB.Observaciones,
            Cambios = cambios,
            TotalCambios = cambios.Count
        }, null);
    }

  
    private static OdontogramaDto Mapear(Odontograma o, Paciente paciente) => new()
    {
        Id = o.Id,
        PacienteId = o.PacienteId,
        PacienteNombre = $"{paciente.Nombres} {paciente.Apellidos}".Trim(),
        OdontologoId = o.OdontologoId,
        OdontologoNombre = o.Odontologo.NombreCompleto,
        Fecha = o.Fecha,
        EsActual = o.EsActual,
        Observaciones = o.Observaciones,
        Dientes = o.Detalles
            .OrderBy(d => d.NumeroDiente)
            .Select(d => new DienteDto
            {
                NumeroDiente = d.NumeroDiente,
                EstadoDentalId = d.EstadoDentalId,
                EstadoDentalNombre = d.EstadoDental.Nombre,
                EstadoDentalColor = d.EstadoDental.Color,
                Observacion = d.Observacion
            })
            .ToList()
    };
}
