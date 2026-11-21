namespace ClinicaDentalAPI.DTOs.Tratamientos;

public class TratamientoDto
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;

    public int? ConsultaId { get; set; }
    public DateTime? ConsultaFecha { get; set; }

    public int TipoTratamientoId { get; set; }
    public string TipoTratamientoNombre { get; set; } = string.Empty;

    public int EstadoTratamientoId { get; set; }
    public string EstadoTratamientoNombre { get; set; } = string.Empty;

    public string? NumeroDiente { get; set; }
    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }
    public DateTime? FechaEstimadaFin { get; set; }
    public DateTime? FechaFinReal { get; set; }

    public string? Observaciones { get; set; }
    public decimal? Costo { get; set; }
}