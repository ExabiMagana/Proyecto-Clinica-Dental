using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Tratamientos;

public class TratamientoUpdateDto
{
    public int? ConsultaId { get; set; }

    [Required]
    public int TipoTratamientoId { get; set; }

    [StringLength(2, MinimumLength = 2)]
    public string? NumeroDiente { get; set; }

    public string? Descripcion { get; set; }

    [Required]
    public DateTime FechaInicio { get; set; }

    public DateTime? FechaEstimadaFin { get; set; }

    public string? Observaciones { get; set; }

    [Range(0, 999999.99)]
    public decimal? Costo { get; set; }
}