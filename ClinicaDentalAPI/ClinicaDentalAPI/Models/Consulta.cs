namespace ClinicaDentalAPI.Models;

public class Consulta
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int? CitaId { get; set; } // opcional
    public int OdontologoId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string MotivoConsulta { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public string? ProcedimientosRealizados { get; set; }
    public string? Recomendaciones { get; set; }
    public string? Medicamentos { get; set; }
    public string? Observaciones { get; set; }



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public Cita? Cita { get; set; }
    public Usuario Odontologo { get; set; } = null!;
    public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
    public ICollection<Archivo> Archivos { get; set; } = new List<Archivo>();
}