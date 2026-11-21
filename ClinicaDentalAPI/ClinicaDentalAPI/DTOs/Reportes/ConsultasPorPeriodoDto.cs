namespace ClinicaDentalAPI.DTOs.Reportes;

public class ConsultasPorPeriodoDto
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public int Total { get; set; }
    public List<ConsultasPorMesDto> PorMes { get; set; } = new();
}

public class ConsultasPorMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public string Etiqueta { get; set; } = string.Empty;
    public int Total { get; set; }
}