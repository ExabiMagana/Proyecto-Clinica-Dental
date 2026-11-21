namespace ClinicaDentalAPI.DTOs.Reportes;

public class ActividadOdontologosDto
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<ActividadOdontologoDto> Odontologos { get; set; } = new();
}

public class ActividadOdontologoDto
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CitasAtendidas { get; set; }
    public int CitasCanceladas { get; set; }
    public int CitasNoAsistio { get; set; }
    public int ConsultasRealizadas { get; set; }
    public int TratamientosIniciados { get; set; }
}