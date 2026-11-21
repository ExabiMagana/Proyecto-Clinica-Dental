using ClinicaDentalAPI.DTOs.Pacientes;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PacientesController : ControllerBase
{
    private readonly PacienteService _service;

    public PacientesController(PacienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] PacienteFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var paciente = await _service.ObtenerAsync(id);
        if (paciente == null)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(paciente);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    public async Task<IActionResult> Crear([FromBody] PacienteCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (paciente, error) = await _service.CrearAsync(dto);
        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = paciente!.Id }, paciente);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] PacienteUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (paciente, error, notFound) = await _service.ActualizarAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return Ok(paciente);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    public async Task<IActionResult> Desactivar(int id)
    {
        var ok = await _service.DesactivarAsync(id);
        if (!ok)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return NoContent();
    }

    [HttpPatch("{id:int}/reactivar")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    public async Task<IActionResult> Reactivar(int id)
    {
        var ok = await _service.ReactivarAsync(id);
        if (!ok)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return NoContent();
    }
}