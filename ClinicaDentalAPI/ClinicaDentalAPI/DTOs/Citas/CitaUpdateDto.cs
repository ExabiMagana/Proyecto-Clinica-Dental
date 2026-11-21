using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Citas;

public class CitaUpdateDto
{
    [Required]
    public int PacienteId { get; set; }

    [Required]
    public int OdontologoId { get; set; }

    [Required]
    public DateTime FechaHoraInicio { get; set; }

    [Required]
    public DateTime FechaHoraFin { get; set; }

    [MaxLength(300)]
    public string? Motivo { get; set; }

    [MaxLength(100)]
    public string? Observaciones { get; set; }
}