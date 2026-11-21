namespace ClinicaDentalAPI.DTOs.Usuarios;

public class UsuarioFiltroDto
{
    public string? Busqueda { get; set; }
    public int? RolId { get; set; }
    public bool? Activo { get; set; }

    public int Pagina { get; set; } = 1;
    public int Tamano { get; set; } = 20;
}