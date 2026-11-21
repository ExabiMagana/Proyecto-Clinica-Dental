using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Usuarios;

public class CambiarPasswordDto
{
    public string? PasswordActual { get; set; }

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string PasswordNueva { get; set; } = string.Empty;
}