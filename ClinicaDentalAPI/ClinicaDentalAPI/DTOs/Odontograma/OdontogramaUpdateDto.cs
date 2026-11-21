using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Odontograma;

public class OdontogramaUpdateDto
{
    [Required]
    public int OdontologoId { get; set; }

    [MaxLength(1000)]
    public string? Observaciones { get; set; }

    [Required]
    public List<DienteUpdateDto> Dientes { get; set; } = new();
}

public class DienteUpdateDto
{
    [Required]
    [StringLength(2, MinimumLength = 2)]
    public string NumeroDiente { get; set; } = string.Empty;

    [Required]
    public int EstadoDentalId { get; set; }

    [MaxLength(300)]
    public string? Observacion { get; set; }
}