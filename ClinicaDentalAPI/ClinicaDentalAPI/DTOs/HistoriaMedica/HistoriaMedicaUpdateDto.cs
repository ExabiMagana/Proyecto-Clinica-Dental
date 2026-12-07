using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.HistoriaMedica;

public class HistoriaMedicaUpdateDto
{
    [MaxLength(2000)]
    public string? ObservacionesGenerales { get; set; }
    public FichaClinicaDto? Ficha { get; set; }

    [Required]
    public List<RespuestaUpdateDto> Respuestas { get; set; } = new();
}

public class FichaClinicaDto
{
    [MaxLength(1000)] public string? Motivo { get; set; }
    [MaxLength(1000)] public string? HistoriaOdontologica { get; set; }
    [MaxLength(1000)] public string? ExamenExtraoral { get; set; }
    [MaxLength(1000)] public string? ExamenOral { get; set; }
    [MaxLength(1000)] public string? ExamenesComplementarios { get; set; }
    [MaxLength(1000)] public string? ExamenRadiografico { get; set; }
    [RegularExpression("^(Buena|Regular|Mala)$")] public string? Higiene { get; set; }
    [MaxLength(1000)] public string? Diagnostico { get; set; }
    [MaxLength(1000)] public string? Plan { get; set; }
    [MaxLength(1000)] public string? Observaciones { get; set; }
}

public class RespuestaUpdateDto
{
    [Required]
    public int PreguntaId { get; set; }

    public string? Valor { get; set; }
}
