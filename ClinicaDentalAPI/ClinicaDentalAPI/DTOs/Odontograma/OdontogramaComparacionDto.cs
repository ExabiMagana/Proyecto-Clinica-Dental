namespace ClinicaDentalAPI.DTOs.Odontograma;

public class OdontogramaComparacionDto
{
    public int PacienteId { get; set; }
    public bool MismaDenticion { get; set; }
    public int VersionAId { get; set; }
    public DateTime VersionAFecha { get; set; }
    public string? VersionAObservaciones { get; set; }
    public int VersionBId { get; set; }
    public DateTime VersionBFecha { get; set; }
    public string? VersionBObservaciones { get; set; }

    public List<CambioDienteDto> Cambios { get; set; } = new();
    public int TotalCambios { get; set; }
}

public class CambioDienteDto
{
    public string NumeroDiente { get; set; } = string.Empty;
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public string? ObservacionAnterior { get; set; }
    public string? ObservacionNueva { get; set; }
}
