namespace ClinicaDentalAPI.Models;

public class OdontogramaDetalle
{
    public int Id { get; set; }
    public int OdontogramaId { get; set; }
    public string NumeroDiente { get; set; } = string.Empty; // "11".."48"
    public int EstadoDentalId { get; set; }
    public string? Observacion { get; set; }



    // Navegación
    public Odontograma Odontograma { get; set; } = null!;
    public EstadoDental EstadoDental { get; set; } = null!;
}