namespace ClinicaDentalAPI.DTOs.Odontograma;

public class OdontogramaDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;

    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
    public bool EsActual { get; set; }
    public string? Observaciones { get; set; }

    public List<DienteDto> Dientes { get; set; } = new();
}