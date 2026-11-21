namespace ClinicaDentalAPI.Models;

public class Odontograma
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public bool EsActual { get; set; }
    public string? Observaciones { get; set; }



    // Navegación
    public Paciente Paciente { get; set; } = null!;
    public Usuario Odontologo { get; set; } = null!;
    public ICollection<OdontogramaDetalle> Detalles { get; set; } = new List<OdontogramaDetalle>();
}