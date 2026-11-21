using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}