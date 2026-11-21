namespace ClinicaDentalAPI.Models;

public class EstadoCita
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;



    // Navegación
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}