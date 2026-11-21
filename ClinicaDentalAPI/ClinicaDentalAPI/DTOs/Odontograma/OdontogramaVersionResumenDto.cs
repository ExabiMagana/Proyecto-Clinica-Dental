namespace ClinicaDentalAPI.DTOs.Odontograma;

public class OdontogramaVersionResumenDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public bool EsActual { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public int TotalDientesRegistrados { get; set; }
}