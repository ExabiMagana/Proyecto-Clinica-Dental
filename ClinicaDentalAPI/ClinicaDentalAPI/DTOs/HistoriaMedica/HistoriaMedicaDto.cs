namespace ClinicaDentalAPI.DTOs.HistoriaMedica;

public class HistoriaMedicaDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string? ObservacionesGenerales { get; set; }
    public FichaClinicaDto? Ficha { get; set; }
    public DateTime FechaActualizacion { get; set; }

    // Todas las preguntas del catálogo con su respuesta (si la hay)
    public List<RespuestaConPreguntaDto> Respuestas { get; set; } = new();
}

public class RespuestaConPreguntaDto
{
    public int PreguntaId { get; set; }
    public string Pregunta { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string TipoRespuesta { get; set; } = string.Empty;
    public int Orden { get; set; }
    public string? Valor { get; set; }
    public DateTime? FechaRegistro { get; set; }
}
