using System.Security.Claims;
using ClinicaDentalAPI.DTOs.Auth;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var resultado = await _authService.LoginAsync(request);

        if (resultado == null)
            return Unauthorized(new { mensaje = "Credenciales incorrectas." });

        return Ok(resultado);
    }


    [HttpGet("perfil")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Perfil()
    {
        var id = User.FindFirstValue("uid");
        var nombre = User.FindFirstValue(ClaimTypes.Name);
        var usuario = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue("unique_name");
        var email = User.FindFirstValue(ClaimTypes.Email)
                    ?? User.FindFirstValue("email");
        var rol = User.FindFirstValue(ClaimTypes.Role);

        return Ok(new
        {
            id,
            nombre,
            usuario,
            email,
            rol
        });
    }
}