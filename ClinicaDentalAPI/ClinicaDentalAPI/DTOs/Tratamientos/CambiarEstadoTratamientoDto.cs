using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Tratamientos;

public class CambiarEstadoTratamientoDto
{
    [Required]
    public int EstadoTratamientoId { get; set; }

    public string? Observaciones { get; set; }
}