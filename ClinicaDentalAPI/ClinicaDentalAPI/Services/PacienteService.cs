using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.DTOs.Pacientes;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class PacienteService
{
    private readonly ClinicaDentalDbContext _db;

    public PacienteService(ClinicaDentalDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResultDto<PacienteDto>> ListarAsync(PacienteFiltroDto filtro)
    {
        var query = _db.Pacientes.AsNoTracking().AsQueryable();

        // Filtro de búsqueda general
        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(p =>
                p.Nombres.Contains(texto) ||
                p.Apellidos.Contains(texto) ||
                (p.Documento != null && p.Documento.Contains(texto)));
        }

        // Filtro activo/inactivo
        if (filtro.Activo.HasValue)
            query = query.Where(p => p.Activo == filtro.Activo.Value);

        // Filtro por sexo
        if (filtro.Sexo.HasValue)
            query = query.Where(p => p.Sexo == filtro.Sexo.Value);

        // Orden por apellidos, nombres
        query = query.OrderBy(p => p.Apellidos).ThenBy(p => p.Nombres);

        // Paginación
        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch
        {
            < 1 => 20,
            > 100 => 100,
            _ => filtro.Tamano
        };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(p => Mapear(p))
            .ToListAsync();

        return new PagedResultDto<PacienteDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }

    public async Task<PacienteDto?> ObtenerAsync(int id)
    {
        var p = await _db.Pacientes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return p == null ? null : Mapear(p);
    }

    public async Task<(PacienteDto? paciente, string? error)> CrearAsync(PacienteCreateDto dto)
    {

        if (!string.IsNullOrWhiteSpace(dto.Documento))
        {
            var existe = await _db.Pacientes
                .AnyAsync(p => p.Documento == dto.Documento);
            if (existe)
                return (null, $"Ya existe un paciente con el documento '{dto.Documento}'.");
        }

        if (ValidarResponsable(dto.FechaNacimiento, dto.Documento, dto.ContactoEmergenciaNombre, dto.ContactoEmergenciaTelefono) is { } errorResponsable)
            return (null, errorResponsable);
        if (dto.FechaNacimiento.Date > DateTime.Today)
            return (null, "La fecha de nacimiento no puede ser futura.");

        var paciente = new Paciente
        {
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Documento = string.IsNullOrWhiteSpace(dto.Documento) ? null : dto.Documento.Trim(),
            FechaNacimiento = dto.FechaNacimiento.Date,
            Sexo = char.ToUpper(dto.Sexo),
            Telefono = dto.Telefono?.Trim(),
            Email = dto.Email?.Trim(),
            Direccion = dto.Direccion?.Trim(),
            ContactoEmergenciaNombre = dto.ContactoEmergenciaNombre?.Trim(),
            ContactoEmergenciaTelefono = dto.ContactoEmergenciaTelefono?.Trim(),
            Observaciones = dto.Observaciones?.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now
        };

        _db.Pacientes.Add(paciente);
        await _db.SaveChangesAsync();

        return (Mapear(paciente), null);
    }

    public async Task<(PacienteDto? paciente, string? error, bool notFound)> ActualizarAsync(int id, PacienteUpdateDto dto)
    {
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        if (paciente == null)
            return (null, null, true);

        if (!string.IsNullOrWhiteSpace(dto.Documento))
        {
            var existe = await _db.Pacientes
                .AnyAsync(p => p.Documento == dto.Documento && p.Id != id);
            if (existe)
                return (null, $"Ya existe otro paciente con el documento '{dto.Documento}'.", false);
        }

        if (ValidarResponsable(dto.FechaNacimiento, dto.Documento, dto.ContactoEmergenciaNombre, dto.ContactoEmergenciaTelefono) is { } errorResponsable)
            return (null, errorResponsable, false);
        if (dto.FechaNacimiento.Date > DateTime.Today)
            return (null, "La fecha de nacimiento no puede ser futura.", false);

        paciente.Nombres = dto.Nombres.Trim();
        paciente.Apellidos = dto.Apellidos.Trim();
        paciente.Documento = string.IsNullOrWhiteSpace(dto.Documento) ? null : dto.Documento.Trim();
        paciente.FechaNacimiento = dto.FechaNacimiento.Date;
        paciente.Sexo = char.ToUpper(dto.Sexo);
        paciente.Telefono = dto.Telefono?.Trim();
        paciente.Email = dto.Email?.Trim();
        paciente.Direccion = dto.Direccion?.Trim();
        paciente.ContactoEmergenciaNombre = dto.ContactoEmergenciaNombre?.Trim();
        paciente.ContactoEmergenciaTelefono = dto.ContactoEmergenciaTelefono?.Trim();
        paciente.Observaciones = dto.Observaciones?.Trim();
        paciente.Activo = dto.Activo;
        paciente.FechaModificacion = DateTime.Now;

        await _db.SaveChangesAsync();
        return (Mapear(paciente), null, false);
    }

    public async Task<bool> DesactivarAsync(int id)
    {
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        if (paciente == null) return false;

        paciente.Activo = false;
        paciente.FechaModificacion = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReactivarAsync(int id)
    {
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        if (paciente == null) return false;

        paciente.Activo = true;
        paciente.FechaModificacion = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }

    private static PacienteDto Mapear(Paciente p) => new()
    {
        Id = p.Id,
        Nombres = p.Nombres,
        Apellidos = p.Apellidos,
        Documento = p.Documento,
        FechaNacimiento = p.FechaNacimiento,
        Edad = CalcularEdad(p.FechaNacimiento),
        Sexo = p.Sexo,
        Telefono = p.Telefono,
        Email = p.Email,
        Direccion = p.Direccion,
        ContactoEmergenciaNombre = p.ContactoEmergenciaNombre,
        ContactoEmergenciaTelefono = p.ContactoEmergenciaTelefono,
        Observaciones = p.Observaciones,
        Activo = p.Activo,
        FechaCreacion = p.FechaCreacion,
        FechaModificacion = p.FechaModificacion
    };

    private static string? ValidarResponsable(DateTime nacimiento, string? documento, string? nombre, string? telefono)
    {
        if (nacimiento.Date > DateTime.Today || CalcularEdad(nacimiento) >= 18) return null;
        if (System.Text.RegularExpressions.Regex.IsMatch(documento?.Trim() ?? "", @"^[0-9]{8}[\s-]?[0-9]$"))
            return "El documento de un paciente menor de 18 años no puede ser un DUI.";
        return string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono)
            ? "Para un paciente menor de 18 años se requiere el nombre y teléfono de su responsable."
            : null;
    }

    internal static int CalcularEdad(DateTime fechaNacimiento)
    {
        var hoy = DateTime.Today;
        var edad = hoy.Year - fechaNacimiento.Year;
        if (fechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
        return edad < 0 ? 0 : edad;
    }
}
