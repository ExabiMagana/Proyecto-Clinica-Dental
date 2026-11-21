namespace ClinicaDentalAPI.DTOs.Citas;

public class CitaDto
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;

    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;

    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public int DuracionMinutos { get; set; }

    public string? Motivo { get; set; }

    public int EstadoCitaId { get; set; }
    public string EstadoCitaNombre { get; set; } = string.Empty;

    public string? Observaciones { get; set; }
    public DateTime FechaCreacion { get; set; }
}