namespace ClinicaDentalAPI.DTOs.Reportes;

public class TratamientosPorTipoDto
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public int Total { get; set; }
    public List<ConteoPorTipoDto> Tipos { get; set; } = new();
}

public class ConteoPorTipoDto
{
    public int TipoTratamientoId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public int Total { get; set; }
}