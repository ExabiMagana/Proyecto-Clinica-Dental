namespace ClinicaDentalAPI.DTOs.Citas;

public class CitaFiltroDto
{
    public DateTime? Desde { get; set; }

    public DateTime? Hasta { get; set; }

    public int? PacienteId { get; set; }
    public int? OdontologoId { get; set; }
    public int? EstadoCitaId { get; set; }

    public string? Busqueda { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}