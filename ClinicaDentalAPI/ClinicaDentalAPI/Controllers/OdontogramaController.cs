using ClinicaDentalAPI.DTOs.Odontograma;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OdontogramaController : ControllerBase
{
    private readonly OdontogramaService _service;

    public OdontogramaController(OdontogramaService service)
    {
        _service = service;
    }

 
    [HttpGet("estados")]
    [ProducesResponseType(typeof(List<EstadoDentalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerEstados()
    {
        var estados = await _service.ObtenerEstadosAsync();
        return Ok(estados);
    }


    [HttpGet("{pacienteId:int}")]
    [ProducesResponseType(typeof(OdontogramaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObtenerActual(int pacienteId)
    {
        var (odontograma, notFound, error) = await _service.ObtenerActualAsync(pacienteId);

        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        if (error != null)
            return StatusCode(500, new { mensaje = error });

        return Ok(odontograma);
    }


    [HttpGet("{pacienteId:int}/historial")]
    [ProducesResponseType(typeof(List<OdontogramaVersionResumenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerHistorial(int pacienteId)
    {
        var (versiones, notFound) = await _service.ObtenerHistorialAsync(pacienteId);
        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(versiones);
    }


    [HttpGet("versiones/{versionId:int}")]
    [ProducesResponseType(typeof(OdontogramaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerVersion(int versionId)
    {
        var odontograma = await _service.ObtenerVersionAsync(versionId);
        if (odontograma == null)
            return NotFound(new { mensaje = "Versión no encontrada." });

        return Ok(odontograma);
    }


    [HttpPost("{pacienteId:int}")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(OdontogramaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Guardar(int pacienteId, [FromBody] OdontogramaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (odontograma, error, notFound) = await _service.GuardarNuevaVersionAsync(pacienteId, dto);

        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(ObtenerVersion), new { versionId = odontograma!.Id }, odontograma);
    }


    [HttpGet("comparar")]
    [ProducesResponseType(typeof(OdontogramaComparacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Comparar([FromQuery] int versionAId, [FromQuery] int versionBId, [FromQuery] int? pacienteId = null)
    {
        var (comparacion, error) = await _service.CompararAsync(versionAId, versionBId, pacienteId);
        if (error != null)
            return BadRequest(new { mensaje = error });

        return Ok(comparacion);
    }
}