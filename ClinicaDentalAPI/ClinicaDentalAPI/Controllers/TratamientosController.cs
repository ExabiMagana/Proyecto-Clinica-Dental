using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Tratamientos;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TratamientosController : ControllerBase
{
    private readonly TratamientoService _service;

    public TratamientosController(TratamientoService service)
    {
        _service = service;
    }


    [HttpGet("tipos")]
    [ProducesResponseType(typeof(List<TipoTratamientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerTipos()
    {
        var tipos = await _service.ObtenerTiposAsync();
        return Ok(tipos);
    }


    [HttpPost("tipos")]
    [Authorize(Roles = "Administrador,Odontologo")]
    public async Task<IActionResult> AgregarTipo([FromBody] TipoTratamientoDto dto)
    {
        var nombre = dto.Nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 100)
            return BadRequest(new { mensaje = "Indica un nombre de tratamiento de hasta 100 caracteres." });
        var tipo = await _service.ObtenerOCrearTipoAsync(nombre);
        return tipo is null
            ? Conflict(new { mensaje = "Ya existe un tipo inactivo con ese nombre." })
            : Ok(tipo);
    }

    [HttpGet("estados")]
    [ProducesResponseType(typeof(List<EstadoTratamientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerEstados()
    {
        var estados = await _service.ObtenerEstadosAsync();
        return Ok(estados);
    }


    [HttpGet("pendientes")]
    [ProducesResponseType(typeof(List<TratamientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerPendientes()
    {
        var lista = await _service.ObtenerPendientesAsync();
        return Ok(lista);
    }


    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TratamientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] TratamientoFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }


    [HttpGet("paciente/{pacienteId:int}")]
    [ProducesResponseType(typeof(List<TratamientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorPaciente(int pacienteId)
    {
        var (tratamientos, notFound) = await _service.ObtenerPorPacienteAsync(pacienteId);
        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(tratamientos);
    }


    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TratamientoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id)
    {
        var tratamiento = await _service.ObtenerAsync(id);
        if (tratamiento == null)
            return NotFound(new { mensaje = "Tratamiento no encontrado." });

        return Ok(tratamiento);
    }


    [HttpPost]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] TratamientoCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (tratamiento, error) = await _service.CrearAsync(dto);
        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = tratamiento!.Id }, tratamiento);
    }


    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] TratamientoUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (tratamiento, error, notFound) = await _service.ActualizarAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Tratamiento no encontrado." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return Ok(tratamiento);
    }


    [HttpPatch("{id:int}/estado")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(typeof(TratamientoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoTratamientoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (tratamiento, error, notFound) = await _service.CambiarEstadoAsync(id, dto);

        if (notFound)
            return NotFound(new { mensaje = "Tratamiento no encontrado." });

        if (error != null)
            return BadRequest(new { mensaje = error });

        return Ok(tratamiento);
    }
}
