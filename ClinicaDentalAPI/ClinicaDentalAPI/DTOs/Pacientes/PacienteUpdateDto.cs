using System.ComponentModel.DataAnnotations;

namespace ClinicaDentalAPI.DTOs.Pacientes;

public class PacienteUpdateDto
{
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [MaxLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Documento { get; set; }

    [Required]
    public DateTime FechaNacimiento { get; set; }

    [Required]
    [RegularExpression("^[MF]$")]
    public char Sexo { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Direccion { get; set; }

    [MaxLength(150)]
    public string? ContactoEmergenciaNombre { get; set; }

    [MaxLength(30)]
    public string? ContactoEmergenciaTelefono { get; set; }

    public string? Observaciones { get; set; }

    public bool Activo { get; set; }
}