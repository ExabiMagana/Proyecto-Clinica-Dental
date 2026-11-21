namespace ClinicaDentalAPI.DTOs.Odontograma;

public class DienteDto
{
    public string NumeroDiente { get; set; } = string.Empty; 
    public int EstadoDentalId { get; set; }
    public string EstadoDentalNombre { get; set; } = string.Empty;
    public string EstadoDentalColor { get; set; } = string.Empty;
    public string? Observacion { get; set; }
}