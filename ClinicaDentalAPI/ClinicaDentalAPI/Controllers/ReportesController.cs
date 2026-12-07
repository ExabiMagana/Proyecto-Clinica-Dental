using ClinicaDentalAPI.DTOs.Reportes;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesController : ControllerBase
{
    private readonly ReporteService _service;

    public ReportesController(ReporteService service)
    {
        _service = service;
    }

    private async Task<IActionResult> ConAlcance<T>(Func<int?, Task<T>> obtener)
    {
        if (!User.IsInRole("Odontologo"))
            return Ok(await obtener(null));
        if (!int.TryParse(User.FindFirstValue("uid"), out var odontologoId) || odontologoId <= 0)
            return Unauthorized(new { mensaje = "No se pudo identificar al odontólogo de esta sesión." });

        return Ok(await obtener(odontologoId));
    }

    // Para dashboard
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenDashboardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Resumen()
    {
        return await ConAlcance(_service.ObtenerResumenAsync);
    }


    [HttpGet("citas-por-periodo")]
    [ProducesResponseType(typeof(CitasPorPeriodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CitasPorPeriodo([FromQuery] ReporteFiltroDto filtro)
    {
        var (desde, hasta, error) = ReporteService.ResolverRango(filtro.Desde, filtro.Hasta);
        if (error != null)
            return BadRequest(new { mensaje = error });

        return await ConAlcance(id => _service.ObtenerCitasPorPeriodoAsync(desde, hasta, id));
    }


    [HttpGet("consultas-por-periodo")]
    [ProducesResponseType(typeof(ConsultasPorPeriodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ConsultasPorPeriodo([FromQuery] ReporteFiltroDto filtro)
    {
        var (desde, hasta, error) = ReporteService.ResolverRango(filtro.Desde, filtro.Hasta);
        if (error != null)
            return BadRequest(new { mensaje = error });

        return await ConAlcance(id => _service.ObtenerConsultasPorPeriodoAsync(desde, hasta, id));
    }


    [HttpGet("tratamientos-por-estado")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientosPorEstadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TratamientosPorEstado()
    {
        return await ConAlcance(_service.ObtenerTratamientosPorEstadoAsync);
    }


    [HttpGet("tratamientos-por-tipo")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientosPorTipoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TratamientosPorTipo(
        [FromQuery] ReporteFiltroDto filtro,
        [FromQuery] int limite = 10)
    {
        var (desde, hasta, error) = ReporteService.ResolverRango(filtro.Desde, filtro.Hasta);
        if (error != null)
            return BadRequest(new { mensaje = error });

        return await ConAlcance(id => _service.ObtenerTratamientosPorTipoAsync(desde, hasta, limite, id));
    }


    [HttpGet("pacientes-nuevos-por-mes")]
    [ProducesResponseType(typeof(PacientesNuevosPorMesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PacientesNuevosPorMes([FromQuery] int? anio)
    {
        var y = anio ?? DateTime.Today.Year;
        if (y < 2000 || y > 2100)
            return BadRequest(new { mensaje = "El año debe estar entre 2000 y 2100." });

        return await ConAlcance(id => _service.ObtenerPacientesNuevosPorMesAsync(y, id));
    }


    [HttpGet("actividad-odontologos")]
    [ProducesResponseType(typeof(ActividadOdontologosDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ActividadOdontologos([FromQuery] ReporteFiltroDto filtro)
    {
        var (desde, hasta, error) = ReporteService.ResolverRango(filtro.Desde, filtro.Hasta);
        if (error != null)
            return BadRequest(new { mensaje = error });

        return await ConAlcance(id => _service.ObtenerActividadOdontologosAsync(desde, hasta, id));
    }
}
