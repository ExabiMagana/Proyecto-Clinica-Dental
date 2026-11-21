namespace ClinicaDentalAPI.Models;

public class EstadoDental
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Color { get; set; } = "#FFFFFF"; // hex para el frontend
    public bool Activo { get; set; } = true;



    // Navegación
    public ICollection<OdontogramaDetalle> Detalles { get; set; } = new List<OdontogramaDetalle>();
}