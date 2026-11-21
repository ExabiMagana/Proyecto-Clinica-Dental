namespace ClinicaDentalAPI.DTOs.Consultas;

public class ConsultaDto
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;

    public int? CitaId { get; set; }
    public DateTime? CitaFechaHora { get; set; } 

    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
    public string MotivoConsulta { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public string? ProcedimientosRealizados { get; set; }
    public string? Recomendaciones { get; set; }
    public string? Medicamentos { get; set; }
    public string? Observaciones { get; set; }
}