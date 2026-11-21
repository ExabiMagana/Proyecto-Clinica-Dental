using System.Security.Claims;
using ClinicaDentalAPI.DTOs.Archivos;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArchivosController : ControllerBase
{
    private readonly ArchivoService _service;

    public ArchivosController(ArchivoService service)
    {
        _service = service;
    }


    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<ArchivoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] ArchivoFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }


    [HttpGet("paciente/{pacienteId:int}")]
    [ProducesResponseType(typeof(List<ArchivoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorPaciente(int pacienteId)
    {
        var (archivos, notFound) = await _service.ObtenerPorPacienteAsync(pacienteId);
        if (notFound)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(archivos);
    }


    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ArchivoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id)
    {
        var archivo = await _service.ObtenerAsync(id);
        if (archivo == null)
            return NotFound(new { mensaje = "Archivo no encontrado." });

        return Ok(archivo);
    }


    [HttpGet("{id:int}/descargar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Descargar(int id)
    {
        var (stream, archivo, error) = await _service.AbrirParaDescargaAsync(id);

        if (error == "Archivo no encontrado.")
            return NotFound(new { mensaje = error });

        if (error != null)
            return StatusCode(500, new { mensaje = error });


        return new FileStreamResult(stream!, archivo!.TipoMime)
        {
            FileDownloadName = archivo.NombreOriginal,
            EnableRangeProcessing = true
        };
    }


    [HttpPost("{pacienteId:int}")]
    [Authorize(Roles = "Administrador,Odontologo,Asistente")]
    [RequestSizeLimit(25 * 1024 * 1024)] // 25 MB (margen por encima del 20 MB del servicio)
    [ProducesResponseType(typeof(ArchivoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Subir(
        int pacienteId,
        [FromForm] int? consultaId,
        [FromForm] string? descripcion,
        IFormFile archivo)
    {

        var uidClaim = User.FindFirstValue("uid");
        if (!int.TryParse(uidClaim, out var usuarioId))
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        var (resultado, error) = await _service.SubirAsync(
            pacienteId, consultaId, descripcion, archivo, usuarioId);

        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = resultado!.Id }, resultado);
    }


    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador,Odontologo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var (ok, error) = await _service.EliminarAsync(id);
        if (!ok)
            return NotFound(new { mensaje = error });

        return NoContent();
    }
}