namespace ClinicaDentalAPI.DTOs.Consultas;

public class ConsultaFiltroDto
{
    public int? PacienteId { get; set; }
    public int? OdontologoId { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }

   
    public bool? ConCita { get; set; }

    
    public string? Busqueda { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}