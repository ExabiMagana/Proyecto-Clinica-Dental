using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Citas;

public class CambiarEstadoCitaDto
{
    [Required]
    public int EstadoCitaId { get; set; }

    [MaxLength(300)]
    public string? Observaciones { get; set; }
}