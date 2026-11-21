using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Consultas;

public class ConsultaCreateDto
{
    [Required]
    public int PacienteId { get; set; }

    
    public int? CitaId { get; set; }

    [Required]
    public int OdontologoId { get; set; }

   
    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "El motivo de consulta es obligatorio.")]
    [MaxLength(300)]
    public string MotivoConsulta { get; set; } = string.Empty;

    public string? Diagnostico { get; set; }
    public string? ProcedimientosRealizados { get; set; }
    public string? Recomendaciones { get; set; }
    public string? Medicamentos { get; set; }
    public string? Observaciones { get; set; }
}