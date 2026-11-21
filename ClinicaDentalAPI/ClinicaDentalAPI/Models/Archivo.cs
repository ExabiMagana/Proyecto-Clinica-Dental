namespace ClinicaDentalAPI.Models;

public class Archivo
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int? ConsultaId { get; set; }
    public string NombreOriginal { get; set; } = string.Empty;
    public string NombreAlmacenado { get; set; } = string.Empty;
    public string RutaRelativa { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public string? Descripcion { get; set; }
    public DateTime FechaSubida { get; set; } = DateTime.Now;
    public int UsuarioSubidaId { get; set; }



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public Consulta? Consulta { get; set; }
    public Usuario UsuarioSubida { get; set; } = null!;
}