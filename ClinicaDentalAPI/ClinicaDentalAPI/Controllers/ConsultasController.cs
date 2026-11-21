using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Consultas;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsultasController : ControllerBase
{
    private readonly ConsultaService _service;

    public ConsultasController(ConsultaService service)
    {
        _service = service;
    }


    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<ConsultaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] ConsultaFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }


    [HttpGet("paciente/{pacienteId:int}")]
    [ProducesResponseType(typeof(List<ConsultaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorPaciente(int pacienteId)
    {
        var (consultas, notFound) = await _service.ObtenerPorPacienteAsync(pacienteId);
        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(consultas);
    }


    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ConsultaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id)
    {
        var consulta = await _service.ObtenerAsync(id);
        if (consulta == null)
            return NotFound(new { mensaje = "Consulta no encontrada." });

        return Ok(consulta);
    }


    [HttpPost]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(ConsultaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] ConsultaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (consulta, error) = await _service.CrearAsync(dto);
        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = consulta!.Id }, consulta);
    }


    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(ConsultaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ConsultaUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (consulta, error, notFound) = await _service.ActualizarAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Consulta no encontrada." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return Ok(consulta);
    }
}