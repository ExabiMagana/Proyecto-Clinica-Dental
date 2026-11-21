namespace ClinicaDentalAPI.DTOs.Archivos;

public class ArchivoFiltroDto
{
    public int? PacienteId { get; set; }
    public int? ConsultaId { get; set; }

    public string? Extension { get; set; }

    public string? TipoMime { get; set; }

    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }

    public string? Busqueda { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}