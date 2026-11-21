namespace ClinicaDentalAPI.Models;

public class HistoriaMedica
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string? ObservacionesGenerales { get; set; }
    public DateTime FechaActualizacion { get; set; } = DateTime.Now;



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public ICollection<HistoriaMedicaRespuesta> Respuestas { get; set; } = new List<HistoriaMedicaRespuesta>();
}