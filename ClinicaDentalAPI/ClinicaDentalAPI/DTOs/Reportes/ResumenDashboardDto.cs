namespace ClinicaDentalAPI.DTOs.Reportes;

public class ResumenDashboardDto
{
    public int PacientesActivos { get; set; }
    public int PacientesNuevosMes { get; set; }
    public int CitasHoy { get; set; }
    public int CitasPendientesHoy { get; set; }
    public int ConsultasMes { get; set; }
    public int TratamientosPendientes { get; set; }
    public int TratamientosEnProceso { get; set; }
    public int ArchivosSubidosMes { get; set; }
}