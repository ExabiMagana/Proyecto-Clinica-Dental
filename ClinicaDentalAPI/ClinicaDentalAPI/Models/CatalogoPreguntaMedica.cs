namespace ClinicaDentalAPI.Models;

public class CatalogoPreguntaMedica
{
    public int Id { get; set; }
    public string Pregunta { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string TipoRespuesta { get; set; } = "SiNo"; // SiNo | Texto | Numero
    public int Orden { get; set; }
    public bool Activo { get; set; } = true;



    // Navegación
    public ICollection<HistoriaMedicaRespuesta> Respuestas { get; set; } = new List<HistoriaMedicaRespuesta>();
}