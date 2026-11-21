namespace ClinicaDentalAPI.DTOs.Reportes;

public class PacientesNuevosPorMesDto
{
    public int Anio { get; set; }
    public int Total { get; set; }
    public List<PacientesPorMesDto> PorMes { get; set; } = new();
}

public class PacientesPorMesDto
{
    public int Mes { get; set; }
    public string Etiqueta { get; set; } = string.Empty;
    public int Total { get; set; }
}