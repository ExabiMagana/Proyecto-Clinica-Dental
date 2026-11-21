namespace ClinicaDentalAPI.DTOs.Archivos;

public class ArchivoDto
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;

    public int? ConsultaId { get; set; }
    public DateTime? ConsultaFecha { get; set; }

    public string NombreOriginal { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public string TamanoLegible { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
    public DateTime FechaSubida { get; set; }

    public int UsuarioSubidaId { get; set; }
    public string UsuarioSubidaNombre { get; set; } = string.Empty;
}