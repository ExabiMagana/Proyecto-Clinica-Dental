using ClinicaDentalAPI.DTOs.Reportes;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

    // Para dashboard
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenDashboardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Resumen()
    {
        var dto = await _service.ObtenerResumenAsync();
        return Ok(dto);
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

        var dto = await _service.ObtenerCitasPorPeriodoAsync(desde, hasta);
        return Ok(dto);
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

        var dto = await _service.ObtenerConsultasPorPeriodoAsync(desde, hasta);
        return Ok(dto);
    }


    [HttpGet("tratamientos-por-estado")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientosPorEstadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TratamientosPorEstado()
    {
        var dto = await _service.ObtenerTratamientosPorEstadoAsync();
        return Ok(dto);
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

        var dto = await _service.ObtenerTratamientosPorTipoAsync(desde, hasta, limite);
        return Ok(dto);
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

        var dto = await _service.ObtenerPacientesNuevosPorMesAsync(y);
        return Ok(dto);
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

        var dto = await _service.ObtenerActividadOdontologosAsync(desde, hasta);
        return Ok(dto);
    }
}