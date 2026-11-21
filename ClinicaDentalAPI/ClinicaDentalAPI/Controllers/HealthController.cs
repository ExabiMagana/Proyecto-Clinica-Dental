using ClinicaDentalAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ClinicaDentalDbContext _db;
    private readonly IConfiguration _config;

    public HealthController(ClinicaDentalDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }


    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            servicio = "ClinicaDentalAPI",
            version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0",
            hora = DateTime.Now
        });
    }


    [HttpGet("full")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Full()
    {
        var dbOk = false;
        var dbMensaje = "";

        try
        {
            dbOk = await _db.Database.CanConnectAsync();
            dbMensaje = dbOk ? "Conexión OK" : "No se pudo conectar";
        }
        catch (Exception ex)
        {
            dbMensaje = $"Error: {ex.Message}";
        }

        var respuesta = new
        {
            status = dbOk ? "ok" : "degraded",
            servicio = "ClinicaDentalAPI",
            version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0",
            hora = DateTime.Now,
            entorno = _config["ASPNETCORE_ENVIRONMENT"] ?? "Unknown",
            baseDatos = new
            {
                conectada = dbOk,
                mensaje = dbMensaje
            }
        };

        return dbOk ? Ok(respuesta) : StatusCode(503, respuesta);
    }
}