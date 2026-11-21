using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Auth;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class AuthService
{
    private readonly ClinicaDentalDbContext _db;
    private readonly PasswordService _passwordService;
    private readonly TokenService _tokenService;

    public AuthService(
        ClinicaDentalDbContext db,
        PasswordService passwordService,
        TokenService tokenService)
    {
        _db = db;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }


    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.NombreUsuario == request.NombreUsuario);

        if (usuario == null || !usuario.Activo)
            return null;

        var valido = _passwordService.Verificar(
            request.Password,
            usuario.PasswordHash,
            usuario.PasswordSalt);

        if (!valido)
            return null;

        usuario.UltimoAcceso = DateTime.Now;
        await _db.SaveChangesAsync();

        var token = _tokenService.GenerarToken(usuario, usuario.Rol.Nombre);
        var expira = DateTime.UtcNow.AddMinutes(120);

        return new LoginResponseDto
        {
            Token = token,
            Expira = expira,
            Usuario = new UsuarioInfoDto
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email,
                Rol = usuario.Rol.Nombre
            }
        };
    }
}