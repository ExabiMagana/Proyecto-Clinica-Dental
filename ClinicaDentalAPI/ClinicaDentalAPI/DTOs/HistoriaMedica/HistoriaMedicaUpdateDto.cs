using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.HistoriaMedica;

public class HistoriaMedicaUpdateDto
{
    [MaxLength(2000)]
    public string? ObservacionesGenerales { get; set; }

    [Required]
    public List<RespuestaUpdateDto> Respuestas { get; set; } = new();
}

public class RespuestaUpdateDto
{
    [Required]
    public int PreguntaId { get; set; }

    public string? Valor { get; set; }
}