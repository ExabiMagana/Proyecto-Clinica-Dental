namespace ClinicaDentalAPI.Models;

public class Cita
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string? Motivo { get; set; }
    public int EstadoCitaId { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public Usuario Odontologo { get; set; } = null!;
    public EstadoCita EstadoCita { get; set; } = null!;
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}