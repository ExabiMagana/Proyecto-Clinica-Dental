using ClinicaDentalAPI.DTOs.Citas;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CitasController : ControllerBase
{
    private readonly CitaService _service;

    public CitasController(CitaService service)
    {
        _service = service;
    }

    [HttpGet("estados")]
    [ProducesResponseType(typeof(List<EstadoCitaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerEstados()
    {
        var estados = await _service.ObtenerEstadosAsync();
        return Ok(estados);
    }


    [HttpGet("hoy")]
    [ProducesResponseType(typeof(List<CitaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerHoy()
    {
        var citas = await _service.ObtenerHoyAsync();
        return Ok(citas);
    }


    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<CitaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] CitaFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id)
    {
        var cita = await _service.ObtenerAsync(id);
        if (cita == null)
            return NotFound(new { mensaje = "Cita no encontrada." });

        return Ok(cita);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CitaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (cita, error) = await _service.CrearAsync(dto);
        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = cita!.Id }, cita);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] CitaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (cita, error, notFound) = await _service.ActualizarAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Cita no encontrada." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return Ok(cita);
    }

    [HttpPatch("{id:int}/estado")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoCitaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (cita, error, notFound) = await _service.CambiarEstadoAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Cita no encontrada." });

        if (error != null)
            return BadRequest(new { mensaje = error });

        return Ok(cita);
    }
}