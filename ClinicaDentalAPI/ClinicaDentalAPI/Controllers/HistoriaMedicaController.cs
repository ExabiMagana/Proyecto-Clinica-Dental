using ClinicaDentalAPI.DTOs.HistoriaMedica;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/historia-medica")]
[Authorize]
public class HistoriaMedicaController : ControllerBase
{
    private readonly HistoriaMedicaService _service;

    public HistoriaMedicaController(HistoriaMedicaService service)
    {
        _service = service;
    }

    [HttpGet("preguntas")]
    [ProducesResponseType(typeof(List<PreguntaMedicaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerCatalogo()
    {
        var catalogo = await _service.ObtenerCatalogoAsync();
        return Ok(catalogo);
    }

    [HttpGet("{pacienteId:int}")]
    [ProducesResponseType(typeof(HistoriaMedicaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int pacienteId)
    {
        var (historia, error, notFound) = await _service.ObtenerPorPacienteAsync(pacienteId);

        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        if (error != null)
            return BadRequest(new { mensaje = error });

        return Ok(historia);
    }

    [HttpPut("{pacienteId:int}")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(HistoriaMedicaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int pacienteId, [FromBody] HistoriaMedicaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (historia, error, notFound) = await _service.ActualizarAsync(pacienteId, dto);

        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        if (error != null)
            return BadRequest(new { mensaje = error });

        return Ok(historia);
    }
}