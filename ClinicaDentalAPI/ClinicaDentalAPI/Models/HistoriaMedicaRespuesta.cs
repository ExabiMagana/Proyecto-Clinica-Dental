namespace ClinicaDentalAPI.Models;

public class HistoriaMedicaRespuesta
{
    public int Id { get; set; }
    public int HistoriaMedicaId { get; set; }
    public int PreguntaId { get; set; }
    public string? Valor { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;



    // Navegación
    public HistoriaMedica HistoriaMedica { get; set; } = null!;
    public CatalogoPreguntaMedica Pregunta { get; set; } = null!;
}