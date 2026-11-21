using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Pacientes;

public class PacienteCreateDto
{
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [MaxLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Documento { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [RegularExpression("^[MF]$", ErrorMessage = "Sexo debe ser 'M', 'F'.")]
    public char Sexo { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Direccion { get; set; }

    [MaxLength(150)]
    public string? ContactoEmergenciaNombre { get; set; }

    [MaxLength(30)]
    public string? ContactoEmergenciaTelefono { get; set; }

    public string? Observaciones { get; set; }
}