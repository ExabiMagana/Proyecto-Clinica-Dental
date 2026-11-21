using ClinicaDentalAPI.Models;
using ClinicaDentalAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Data;

public static class DbSeeder
{
    public static async Task SembrarUsuariosInicialesAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicaDentalDbContext>();
        var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();
        var configuracion = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // ¿Ya existe el admin? Si no, lo creamos.
        var passwordAdministrador = configuracion["UsuariosIniciales:Administrador"];
        if (Configurada(passwordAdministrador) && !await db.Usuarios.AnyAsync(u => u.NombreUsuario == "admin"))
        {
            var (hash, salt) = passwordService.CrearHash(passwordAdministrador!);
            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "admin",
                NombreCompleto = "Administrador del Sistema",
                Email = "admin@clinicadental.local",
                PasswordHash = hash,
                PasswordSalt = salt,
                RolId = 1, // Administrador
                Activo = true,
                FechaCreacion = DateTime.Now
            });
        }

        // Usuario Asistente de prueba
        var passwordAsistente = configuracion["UsuariosIniciales:Asistente"];
        if (Configurada(passwordAsistente) && !await db.Usuarios.AnyAsync(u => u.NombreUsuario == "asistente"))
        {
            var (hash, salt) = passwordService.CrearHash(passwordAsistente!);
            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "asistente",
                NombreCompleto = "Asistente de Recepción",
                Email = "asistente@clinicadental.local",
                PasswordHash = hash,
                PasswordSalt = salt,
                RolId = 3, // Asistente
                Activo = true,
                FechaCreacion = DateTime.Now
            });
        }

        // Usuario Odontólogo de prueba
        var passwordOdontologo = configuracion["UsuariosIniciales:Odontologo"];
        if (Configurada(passwordOdontologo) && !await db.Usuarios.AnyAsync(u => u.NombreUsuario == "odontologo"))
        {
            var (hash, salt) = passwordService.CrearHash(passwordOdontologo!);
            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "odontologo",
                NombreCompleto = "Dr. Juan Pérez",
                Email = "odontologo@clinicadental.local",
                PasswordHash = hash,
                PasswordSalt = salt,
                RolId = 2, // Odontologo
                Activo = true,
                FechaCreacion = DateTime.Now
            });
        }

        await db.SaveChangesAsync();
    }

    private static bool Configurada(string? clave) =>
        !string.IsNullOrWhiteSpace(clave) && clave != "CAMBIAR";
}
