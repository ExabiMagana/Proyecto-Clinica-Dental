namespace ClinicaDentalAPI.Models;

public class Paciente
{
    public int Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public char Sexo { get; set; } // 'M', 'F'
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public string? ContactoEmergenciaNombre { get; set; }
    public string? ContactoEmergenciaTelefono { get; set; }
    public string? Observaciones { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime? FechaModificacion { get; set; }



    // Navegación
    public HistoriaMedica? HistoriaMedica { get; set; }
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<Odontograma> Odontogramas { get; set; } = new List<Odontograma>();
    public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
    public ICollection<Archivo> Archivos { get; set; } = new List<Archivo>();
}