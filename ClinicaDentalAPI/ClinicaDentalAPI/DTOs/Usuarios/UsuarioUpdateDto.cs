using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Usuarios;

public class UsuarioUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public int RolId { get; set; }

    [Required]
    public bool Activo { get; set; }
}