namespace ClinicaDentalAPI.Models;

public class EstadoTratamiento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;



    // Navegación
    public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}