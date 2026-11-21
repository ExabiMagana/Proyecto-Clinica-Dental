namespace ClinicaDentalAPI.DTOs.Pacientes;

public class PacienteFiltroDto
{
    public string? Busqueda { get; set; }

    public bool? Activo { get; set; }

    public char? Sexo { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}