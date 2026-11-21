using System.Text.RegularExpressions;
using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Usuarios;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class UsuarioService
{
    private readonly ClinicaDentalDbContext _db;
    private readonly PasswordService _passwordService;

    public UsuarioService(ClinicaDentalDbContext db, PasswordService passwordService)
    {
        _db = db;
        _passwordService = passwordService;
    }


    public async Task<List<RolDto>> ObtenerRolesAsync()
    {
        return await _db.Roles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .Select(r => new RolDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion
            })
            .ToListAsync();
    }

    public async Task<List<OdontologoCompactoDto>> ObtenerOdontologosAsync()
    {
        return await _db.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .Where(u => u.Activo && (u.Rol.Nombre == "Odontologo" || u.Rol.Nombre == "Administrador"))
            .OrderBy(u => u.NombreCompleto)
            .Select(u => new OdontologoCompactoDto
            {
                Id = u.Id,
                NombreCompleto = u.NombreCompleto,
                RolNombre = u.Rol.Nombre
            })
            .ToListAsync();
    }


    // Listar
    public async Task<PagedResultDto<UsuarioDto>> ListarAsync(UsuarioFiltroDto filtro)
    {
        var query = _db.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(u =>
                u.NombreUsuario.Contains(texto) ||
                u.NombreCompleto.Contains(texto) ||
                u.Email.Contains(texto));
        }

        if (filtro.RolId.HasValue)
            query = query.Where(u => u.RolId == filtro.RolId.Value);

        if (filtro.Activo.HasValue)
            query = query.Where(u => u.Activo == filtro.Activo.Value);

        query = query.OrderBy(u => u.NombreCompleto);

        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch { < 1 => 20, > 100 => 100, _ => filtro.Tamano };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(u => Mapear(u))
            .ToListAsync();

        return new PagedResultDto<UsuarioDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }


    public async Task<UsuarioDto?> ObtenerAsync(int id)
    {
        var u = await _db.Usuarios
            .AsNoTracking()
            .Include(x => x.Rol)
            .FirstOrDefaultAsync(x => x.Id == id);

        return u == null ? null : Mapear(u);
    }

    
    // Crear
    public async Task<(UsuarioDto? usuario, string? error)> CrearAsync(UsuarioCreateDto dto)
    {
        // Validar contraseña
        var errorPwd = ValidarPasswordFuerte(dto.Password);
        if (errorPwd != null)
            return (null, errorPwd);

        // Usuario Existente
        var existeUsuario = await _db.Usuarios
            .AnyAsync(u => u.NombreUsuario == dto.NombreUsuario);
        if (existeUsuario)
            return (null, $"Ya existe un usuario con el nombre '{dto.NombreUsuario}'.");

        var existeEmail = await _db.Usuarios
            .AnyAsync(u => u.Email == dto.Email);
        if (existeEmail)
            return (null, $"Ya existe un usuario con el email '{dto.Email}'.");

        // Validar rol
        var rol = await _db.Roles.FirstOrDefaultAsync(r => r.Id == dto.RolId);
        if (rol == null)
            return (null, "El rol indicado no existe.");

        var (hash, salt) = _passwordService.CrearHash(dto.Password);

        var usuario = new Usuario
        {
            NombreUsuario = dto.NombreUsuario.Trim(),
            NombreCompleto = dto.NombreCompleto.Trim(),
            Email = dto.Email.Trim(),
            PasswordHash = hash,
            PasswordSalt = salt,
            RolId = dto.RolId,
            Activo = true,
            FechaCreacion = DateTime.Now
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return (await ObtenerAsync(usuario.Id), null);
    }

   
    // Actualizar
    public async Task<(UsuarioDto? usuario, string? error, bool notFound)> ActualizarAsync(
        int id, UsuarioUpdateDto dto, int usuarioActualId)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario == null)
            return (null, null, true);

        // Email Existente
        var existeEmail = await _db.Usuarios
            .AnyAsync(u => u.Email == dto.Email && u.Id != id);
        if (existeEmail)
            return (null, $"Ya existe otro usuario con el email '{dto.Email}'.", false);

        // Validar rol
        var rol = await _db.Roles.FirstOrDefaultAsync(r => r.Id == dto.RolId);
        if (rol == null)
            return (null, "El rol indicado no existe.", false);

        // No permitir que un admin se desactive a sí mismo
        if (usuario.Id == usuarioActualId && !dto.Activo)
            return (null, "No puedes desactivar tu propio usuario.", false);

        // No permitir que un admin se cambie su propio rol
        if (usuario.Id == usuarioActualId && dto.RolId != usuario.RolId)
            return (null, "No puedes cambiar tu propio rol.", false);

        // Validar que no sea el último admin activo
        var esAdminActual = usuario.Rol.Nombre == "Administrador" && usuario.Activo;
        var seguiraSiendoAdminActivo = dto.Activo && rol.Nombre == "Administrador";

        if (esAdminActual && !seguiraSiendoAdminActivo)
        {
            var adminsActivos = await _db.Usuarios
                .Include(u => u.Rol)
                .CountAsync(u => u.Activo && u.Rol.Nombre == "Administrador" && u.Id != id);

            if (adminsActivos == 0)
                return (null, "No se puede desactivar o degradar al último administrador activo.", false);
        }

        usuario.NombreCompleto = dto.NombreCompleto.Trim();
        usuario.Email = dto.Email.Trim();
        usuario.RolId = dto.RolId;
        usuario.Activo = dto.Activo;

        await _db.SaveChangesAsync();

        return (await ObtenerAsync(usuario.Id), null, false);
    }

    

    // Cambio de contraseña
    public async Task<(bool ok, string? error, bool notFound, bool forbidden)> CambiarPasswordAsync(
        int usuarioIdObjetivo, CambiarPasswordDto dto, int usuarioActualId, bool esAdmin)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioIdObjetivo);
        if (usuario == null)
            return (false, null, true, false);

        var cambiandoOtro = usuarioIdObjetivo != usuarioActualId;

        // Usuario solo puede cambiar su propia contraseña
        if (cambiandoOtro && !esAdmin)
            return (false, null, false, true);

        // Usuario debe enviar la contraseña actual
        if (!cambiandoOtro && !esAdmin)
        {
            if (string.IsNullOrWhiteSpace(dto.PasswordActual))
                return (false, "Debes indicar tu contraseña actual.", false, false);

            var okActual = _passwordService.Verificar(
                dto.PasswordActual, usuario.PasswordHash, usuario.PasswordSalt);
            if (!okActual)
                return (false, "La contraseña actual es incorrecta.", false, false);
        }

        // Validar formato
        var errorPwd = ValidarPasswordFuerte(dto.PasswordNueva);
        if (errorPwd != null)
            return (false, errorPwd, false, false);

        var (hash, salt) = _passwordService.CrearHash(dto.PasswordNueva);
        usuario.PasswordHash = hash;
        usuario.PasswordSalt = salt;

        await _db.SaveChangesAsync();
        return (true, null, false, false);
    }

    

    private static string? ValidarPasswordFuerte(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return "La contraseña debe tener al menos 8 caracteres.";

        if (!Regex.IsMatch(password, "[A-Z]"))
            return "La contraseña debe incluir al menos una letra mayúscula.";

        if (!Regex.IsMatch(password, "[a-z]"))
            return "La contraseña debe incluir al menos una letra minúscula.";

        if (!Regex.IsMatch(password, "[0-9]"))
            return "La contraseña debe incluir al menos un dígito.";

        return null;
    }

    private static UsuarioDto Mapear(Usuario u) => new()
    {
        Id = u.Id,
        NombreUsuario = u.NombreUsuario,
        NombreCompleto = u.NombreCompleto,
        Email = u.Email,
        RolId = u.RolId,
        RolNombre = u.Rol.Nombre,
        Activo = u.Activo,
        FechaCreacion = u.FechaCreacion,
        UltimoAcceso = u.UltimoAcceso
    };
}