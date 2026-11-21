namespace ClinicaDentalAPI.DTOs.HistoriaMedica;

public class RespuestaMedicaDto
{
    public int PreguntaId { get; set; }
    public string? Valor { get; set; }
    public DateTime FechaRegistro { get; set; }
}