using System.Security.Claims;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Usuarios;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _service;

    public UsuariosController(UsuarioService service)
    {
        _service = service;
    }


    [HttpGet("roles")]
    [ProducesResponseType(typeof(List<RolDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Roles()
    {
        var roles = await _service.ObtenerRolesAsync();
        return Ok(roles);
    }


    [HttpGet("odontologos")]
    [ProducesResponseType(typeof(List<OdontologoCompactoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Odontologos()
    {
        var lista = await _service.ObtenerOdontologosAsync();
        return Ok(lista);
    }


    [HttpGet]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(PagedResultDto<UsuarioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar([FromQuery] UsuarioFiltroDto filtro)
    {
        var resultado = await _service.ListarAsync(filtro);
        return Ok(resultado);
    }


    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id)
    {
        var usuario = await _service.ObtenerAsync(id);
        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado." });

        return Ok(usuario);
    }


    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] UsuarioCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (usuario, error) = await _service.CrearAsync(dto);
        if (error != null)
            return Conflict(new { mensaje = error });

        return CreatedAtAction(nameof(Obtener), new { id = usuario!.Id }, usuario);
    }


    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] UsuarioUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var usuarioActualId = ObtenerUsuarioActualId();
        if (usuarioActualId == null)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        var (usuario, error, notFound) = await _service.ActualizarAsync(id, dto, usuarioActualId.Value);

        if (notFound)
            return NotFound(new { mensaje = "Usuario no encontrado." });

        if (error != null)
            return Conflict(new { mensaje = error });

        return Ok(usuario);
    }


    [HttpPatch("{id:int}/cambiar-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarPassword(int id, [FromBody] CambiarPasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var usuarioActualId = ObtenerUsuarioActualId();
        if (usuarioActualId == null)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        var esAdmin = User.IsInRole("Administrador");

        var (ok, error, notFound, forbidden) = await _service.CambiarPasswordAsync(
            id, dto, usuarioActualId.Value, esAdmin);

        if (notFound)
            return NotFound(new { mensaje = "Usuario no encontrado." });

        if (forbidden)
            return Forbid();

        if (!ok)
            return BadRequest(new { mensaje = error });

        return NoContent();
    }


    [HttpGet("mi-perfil")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MiPerfil()
    {
        var usuarioActualId = ObtenerUsuarioActualId();
        if (usuarioActualId == null)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        var usuario = await _service.ObtenerAsync(usuarioActualId.Value);
        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado." });

        return Ok(usuario);
    }


    private int? ObtenerUsuarioActualId()
    {
        var uid = User.FindFirstValue("uid");
        return int.TryParse(uid, out var id) ? id : null;
    }
}