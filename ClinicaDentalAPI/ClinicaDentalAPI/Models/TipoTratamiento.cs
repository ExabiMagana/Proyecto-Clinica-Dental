namespace ClinicaDentalAPI.Models;

public class TipoTratamiento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;



    // Navegación
    public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}