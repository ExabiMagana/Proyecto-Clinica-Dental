namespace ClinicaDentalAPI.DTOs.HistoriaMedica;

public class PreguntaMedicaDto
{
    public int Id { get; set; }
    public string Pregunta { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string TipoRespuesta { get; set; } = string.Empty;
    public int Orden { get; set; }
}