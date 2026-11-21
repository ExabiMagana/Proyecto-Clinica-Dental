namespace ClinicaDentalAPI.Models;

public class Tratamiento
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int? ConsultaId { get; set; }
    public int TipoTratamientoId { get; set; }
    public int EstadoTratamientoId { get; set; }
    public string? NumeroDiente { get; set; }
    public string? Descripcion { get; set; }
    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public DateTime? FechaEstimadaFin { get; set; }
    public DateTime? FechaFinReal { get; set; }
    public string? Observaciones { get; set; }
    public decimal? Costo { get; set; }



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public Consulta? Consulta { get; set; }
    public TipoTratamiento TipoTratamiento { get; set; } = null!;
    public EstadoTratamiento EstadoTratamiento { get; set; } = null!;
}