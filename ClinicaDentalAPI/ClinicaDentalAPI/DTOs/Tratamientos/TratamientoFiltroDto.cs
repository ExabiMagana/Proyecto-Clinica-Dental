namespace ClinicaDentalAPI.DTOs.Tratamientos;

public class TratamientoFiltroDto
{
    public int? PacienteId { get; set; }
    public int? ConsultaId { get; set; }
    public int? TipoTratamientoId { get; set; }
    public int? EstadoTratamientoId { get; set; }
    public string? NumeroDiente { get; set; }

    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }

    public string? Busqueda { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}