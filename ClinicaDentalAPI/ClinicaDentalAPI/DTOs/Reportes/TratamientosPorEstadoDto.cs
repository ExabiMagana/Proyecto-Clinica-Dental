namespace ClinicaDentalAPI.DTOs.Reportes;

public class TratamientosPorEstadoDto
{
    public List<ConteoPorEstadoTratamientoDto> Estados { get; set; } = new();
    public int Total { get; set; }
}

public class ConteoPorEstadoTratamientoDto
{
    public string Estado { get; set; } = string.Empty;
    public int Total { get; set; }
    public decimal Porcentaje { get; set; }
}