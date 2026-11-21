namespace ClinicaDentalAPI.DTOs.Reportes;

public class CitasPorPeriodoDto
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public int Total { get; set; }
    public List<CitasPorMesDto> PorMes { get; set; } = new();
    public List<ConteoPorEstadoDto> PorEstado { get; set; } = new();
}

public class CitasPorMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public string Etiqueta { get; set; } = string.Empty;
    public int Total { get; set; }
}

public class ConteoPorEstadoDto
{
    public string Estado { get; set; } = string.Empty;
    public int Total { get; set; }
}