using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.HistoriaMedica;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicaDentalAPI.Services;

public class HistoriaMedicaService
{
    private const string PrefijoFicha = "@ficha:v1:";
    private sealed record FichaGuardada(string? Nota, FichaClinicaDto Ficha);

    private static FichaGuardada? LeerFicha(string? valor)
    {
        if (valor?.StartsWith(PrefijoFicha, StringComparison.Ordinal) != true) return null;
        try { return JsonSerializer.Deserialize<FichaGuardada>(valor[PrefijoFicha.Length..]); }
        catch (JsonException) { return null; }
    }
    private readonly ClinicaDentalDbContext _db;

    public HistoriaMedicaService(ClinicaDentalDbContext db)
    {
        _db = db;
    }

    public async Task<List<PreguntaMedicaDto>> ObtenerCatalogoAsync()
    {
        return await _db.CatalogoPreguntasMedicas
            .AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Orden)
            .Select(p => new PreguntaMedicaDto
            {
                Id = p.Id,
                Pregunta = p.Pregunta,
                Categoria = p.Categoria,
                TipoRespuesta = p.TipoRespuesta,
                Orden = p.Orden
            })
            .ToListAsync();
    }

    public async Task<(HistoriaMedicaDto? historia, string? error, bool notFound)> ObtenerPorPacienteAsync(int pacienteId)
    {
        var paciente = await _db.Pacientes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == pacienteId);

        if (paciente == null)
            return (null, null, true);

        var historia = await _db.HistoriasMedicas
            .FirstOrDefaultAsync(h => h.PacienteId == pacienteId);

        if (historia == null)
        {
            historia = new HistoriaMedica
            {
                PacienteId = pacienteId,
                FechaActualizacion = DateTime.Now
            };
            _db.HistoriasMedicas.Add(historia);
            await _db.SaveChangesAsync();
        }

        return (await ConstruirDtoAsync(historia, paciente), null, false);
    }

    public async Task<(HistoriaMedicaDto? historia, string? error, bool notFound)> ActualizarAsync(
        int pacienteId, HistoriaMedicaUpdateDto dto)
    {
        var paciente = await _db.Pacientes
            .FirstOrDefaultAsync(p => p.Id == pacienteId);

        if (paciente == null)
            return (null, null, true);

        var historia = await _db.HistoriasMedicas
            .FirstOrDefaultAsync(h => h.PacienteId == pacienteId);

        if (historia == null)
        {
            historia = new HistoriaMedica { PacienteId = pacienteId };
            _db.HistoriasMedicas.Add(historia);
            await _db.SaveChangesAsync();
        }

        var preguntaIds = dto.Respuestas.Select(r => r.PreguntaId).Distinct().ToList();
        var preguntas = await _db.CatalogoPreguntasMedicas
            .Where(p => preguntaIds.Contains(p.Id) && p.Activo)
            .ToDictionaryAsync(p => p.Id);

        foreach (var r in dto.Respuestas)
        {
            if (!preguntas.TryGetValue(r.PreguntaId, out var pregunta))
                return (null, $"La pregunta con Id {r.PreguntaId} no existe o está inactiva.", false);

            if (!AplicaAlPaciente(pregunta, paciente))
                return (null, $"La pregunta '{pregunta.Pregunta}' no aplica a este paciente.", false);

            var error = ValidarValor(pregunta, r.Valor);
            if (error != null)
                return (null, error, false);
        }

        var nota = dto.ObservacionesGenerales?.Trim();
        var ficha = dto.Ficha ?? LeerFicha(historia.ObservacionesGenerales)?.Ficha;
        historia.ObservacionesGenerales = ficha is null
            ? nota : PrefijoFicha + JsonSerializer.Serialize(new FichaGuardada(nota, ficha));
        historia.FechaActualizacion = DateTime.Now;

        
        var respuestasExistentes = await _db.HistoriaMedicaRespuestas
            .Where(r => r.HistoriaMedicaId == historia.Id)
            .ToDictionaryAsync(r => r.PreguntaId);

        foreach (var r in dto.Respuestas)
        {
            var valorNormalizado = NormalizarValor(preguntas[r.PreguntaId], r.Valor);

            if (respuestasExistentes.TryGetValue(r.PreguntaId, out var existente))
            {
                existente.Valor = valorNormalizado;
                existente.FechaRegistro = DateTime.Now;
            }
            else
            {
                _db.HistoriaMedicaRespuestas.Add(new HistoriaMedicaRespuesta
                {
                    HistoriaMedicaId = historia.Id,
                    PreguntaId = r.PreguntaId,
                    Valor = valorNormalizado,
                    FechaRegistro = DateTime.Now
                });
            }
        }

        await _db.SaveChangesAsync();

        return (await ConstruirDtoAsync(historia, paciente), null, false);
    }

    private async Task<HistoriaMedicaDto> ConstruirDtoAsync(HistoriaMedica historia, Paciente paciente)
    {
        // preguntas activas ordenadas
        var preguntas = await _db.CatalogoPreguntasMedicas
            .AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Orden)
            .ToListAsync();

        // Filtrar preguntas que no aplican al sexo del paciente
            preguntas = preguntas
            .Where(p => AplicaAlPaciente(p, paciente))
            .ToList();

        // respuestas existentes
        var respuestas = await _db.HistoriaMedicaRespuestas
            .AsNoTracking()
            .Where(r => r.HistoriaMedicaId == historia.Id)
            .ToDictionaryAsync(r => r.PreguntaId);

        var lista = new List<RespuestaConPreguntaDto>();
        foreach (var p in preguntas)
        {
            respuestas.TryGetValue(p.Id, out var resp);
            lista.Add(new RespuestaConPreguntaDto
            {
                PreguntaId = p.Id,
                Pregunta = p.Pregunta,
                Categoria = p.Categoria,
                TipoRespuesta = p.TipoRespuesta,
                Orden = p.Orden,
                Valor = resp?.Valor,
                FechaRegistro = resp?.FechaRegistro
            });
        }

        var fichaGuardada = LeerFicha(historia.ObservacionesGenerales);
        return new HistoriaMedicaDto
        {
            Id = historia.Id,
            PacienteId = paciente.Id,
            PacienteNombre = $"{paciente.Nombres} {paciente.Apellidos}".Trim(),
            ObservacionesGenerales = fichaGuardada is null ? historia.ObservacionesGenerales : fichaGuardada.Nota,
            Ficha = fichaGuardada?.Ficha,
            FechaActualizacion = historia.FechaActualizacion,
            Respuestas = lista
        };
    }

    private static string? ValidarValor(CatalogoPreguntaMedica pregunta, string? valor)
    {
        // Valor vacío es válido
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        return pregunta.TipoRespuesta switch
        {
            "SiNo" when valor is not ("Si" or "No") =>
                $"La pregunta '{pregunta.Pregunta}' solo acepta 'Si' o 'No'.",
            "Numero" when !decimal.TryParse(valor, out _) =>
                $"La pregunta '{pregunta.Pregunta}' requiere un valor numérico.",
            _ => null
        };
    }

    private static string? NormalizarValor(CatalogoPreguntaMedica pregunta, string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        return pregunta.TipoRespuesta switch
        {
            "SiNo" => valor.Trim(),
            "Numero" => decimal.Parse(valor.Trim()).ToString(),
            _ => valor.Trim()
        };
    }

    private static bool AplicaAlPaciente(CatalogoPreguntaMedica pregunta, Paciente paciente)
    {
        if (pregunta.Categoria == "Ginecologico" && paciente.Sexo == 'M')
            return false;

        return true;
    }
}
