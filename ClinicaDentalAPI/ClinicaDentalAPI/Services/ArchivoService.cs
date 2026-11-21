using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.DTOs.Archivos;
using ClinicaDentalAPI.DTOs.Common;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Services;

public class ArchivoService
{
    private static readonly Dictionary<string, string[]> TiposPermitidos = new()
    {
        ["image/jpeg"] = new[] { ".jpg", ".jpeg" },
        ["image/png"] = new[] { ".png" },
        ["image/webp"] = new[] { ".webp" },
        ["image/gif"] = new[] { ".gif" },
        ["application/pdf"] = new[] { ".pdf" },
        ["application/msword"] = new[] { ".doc" },
        ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"] = new[] { ".docx" }
    };

    private readonly ClinicaDentalDbContext _db;
    private readonly IConfiguration _config;
    private readonly string _rutaBaseAbsoluta;
    private readonly long _tamanoMaximoBytes;

    public ArchivoService(ClinicaDentalDbContext db, IConfiguration config, IWebHostEnvironment env)
    {
        _db = db;
        _config = config;

        var rutaRelativa = _config["Archivos:RutaBase"] ?? "uploads";

        _rutaBaseAbsoluta = Path.IsPathRooted(rutaRelativa)
            ? rutaRelativa
            : Path.Combine(env.ContentRootPath, rutaRelativa);

        var maxMB = int.TryParse(_config["Archivos:TamanoMaximoMB"], out var mb) ? mb : 20;
        _tamanoMaximoBytes = maxMB * 1024L * 1024L;

        Directory.CreateDirectory(_rutaBaseAbsoluta);
    }

    public async Task<PagedResultDto<ArchivoDto>> ListarAsync(ArchivoFiltroDto filtro)
    {
        var query = _db.Archivos
            .AsNoTracking()
            .Include(a => a.Paciente)
            .Include(a => a.Consulta)
            .Include(a => a.UsuarioSubida)
            .AsQueryable();

        if (filtro.PacienteId.HasValue)
            query = query.Where(a => a.PacienteId == filtro.PacienteId.Value);

        if (filtro.ConsultaId.HasValue)
            query = query.Where(a => a.ConsultaId == filtro.ConsultaId.Value);

        if (!string.IsNullOrWhiteSpace(filtro.TipoMime))
        {
            var tm = filtro.TipoMime.Trim();
            query = query.Where(a => a.TipoMime.StartsWith(tm));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Extension))
        {
            var ext = filtro.Extension.Trim().ToLowerInvariant();
            if (!ext.StartsWith(".")) ext = "." + ext;
            query = query.Where(a => a.NombreOriginal.ToLower().EndsWith(ext));
        }

        if (filtro.Desde.HasValue)
            query = query.Where(a => a.FechaSubida >= filtro.Desde.Value.Date);

        if (filtro.Hasta.HasValue)
        {
            var hasta = filtro.Hasta.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(a => a.FechaSubida <= hasta);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda.Trim();
            query = query.Where(a =>
                a.NombreOriginal.Contains(texto) ||
                (a.Descripcion != null && a.Descripcion.Contains(texto)));
        }

        query = query.OrderByDescending(a => a.FechaSubida);

        var pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        var tamano = filtro.Tamano switch { < 1 => 20, > 100 => 100, _ => filtro.Tamano };

        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(a => Mapear(a))
            .ToListAsync();

        return new PagedResultDto<ArchivoDto>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamano)
        };
    }


    // Archivos del paciente
    public async Task<(List<ArchivoDto>? archivos, bool notFound)> ObtenerPorPacienteAsync(int pacienteId)
    {
        var existe = await _db.Pacientes.AnyAsync(p => p.Id == pacienteId);
        if (!existe)
            return (null, true);

        var lista = await _db.Archivos
            .AsNoTracking()
            .Include(a => a.Paciente)
            .Include(a => a.Consulta)
            .Include(a => a.UsuarioSubida)
            .Where(a => a.PacienteId == pacienteId)
            .OrderByDescending(a => a.FechaSubida)
            .Select(a => Mapear(a))
            .ToListAsync();

        return (lista, false);
    }

    
    // Datos, no el archivo, por ID
    public async Task<ArchivoDto?> ObtenerAsync(int id)
    {
        var a = await _db.Archivos
            .AsNoTracking()
            .Include(x => x.Paciente)
            .Include(x => x.Consulta)
            .Include(x => x.UsuarioSubida)
            .FirstOrDefaultAsync(x => x.Id == id);

        return a == null ? null : Mapear(a);
    }

    
    public async Task<(FileStream? stream, Archivo? archivo, string? error)> AbrirParaDescargaAsync(int id)
    {
        var archivo = await _db.Archivos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (archivo == null)
            return (null, null, "Archivo no encontrado.");

        var rutaCompleta = Path.Combine(_rutaBaseAbsoluta, archivo.RutaRelativa);

        if (!File.Exists(rutaCompleta))
            return (null, null, "El archivo físico no se encuentra en el servidor.");

        var stream = new FileStream(
            rutaCompleta,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 64 * 1024,
            useAsync: true);

        return (stream, archivo, null);
    }


    // Subir Archivo
    public async Task<(ArchivoDto? archivo, string? error)> SubirAsync(
        int pacienteId, int? consultaId, string? descripcion,
        IFormFile file, int usuarioId)
    {
        // Validar paciente
        var paciente = await _db.Pacientes.FirstOrDefaultAsync(p => p.Id == pacienteId);
        if (paciente == null)
            return (null, "El paciente indicado no existe.");
        if (!paciente.Activo)
            return (null, "El paciente está inactivo.");

        // Validar usuario
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId);
        if (usuario == null || !usuario.Activo)
            return (null, "El usuario indicado no existe o está inactivo.");

        // Validar consulta (si viene)
        if (consultaId.HasValue)
        {
            var consulta = await _db.Consultas
                .FirstOrDefaultAsync(c => c.Id == consultaId.Value);
            if (consulta == null)
                return (null, "La consulta indicada no existe.");
            if (consulta.PacienteId != pacienteId)
                return (null, "La consulta no pertenece al paciente indicado.");
        }

        // Validaciones del archivo
        if (file == null || file.Length == 0)
            return (null, "No se recibió ningún archivo.");

        if (file.Length > _tamanoMaximoBytes)
        {
            var maxMB = _tamanoMaximoBytes / (1024 * 1024);
            return (null, $"El archivo supera el tamaño máximo permitido ({maxMB} MB).");
        }

        var contentType = (file.ContentType ?? "").ToLowerInvariant();
        if (!TiposPermitidos.TryGetValue(contentType, out var extensionesPermitidas))
            return (null, $"Tipo de archivo no permitido: '{file.ContentType}'.");

        var extensionOriginal = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extensionOriginal) || !extensionesPermitidas.Contains(extensionOriginal))
            return (null, $"La extensión '{extensionOriginal}' no coincide con el tipo de archivo '{contentType}'.");

        // Preparar la ruta en disco
        var ahora = DateTime.Now;
        var subcarpeta = Path.Combine(ahora.Year.ToString("D4"), ahora.Month.ToString("D2"));
        var carpetaDestino = Path.Combine(_rutaBaseAbsoluta, subcarpeta);
        Directory.CreateDirectory(carpetaDestino);

        var nombreAlmacenado = $"{Guid.NewGuid():N}{extensionOriginal}";
        var rutaRelativa = Path.Combine(subcarpeta, nombreAlmacenado).Replace('\\', '/');
        var rutaCompletaDestino = Path.Combine(_rutaBaseAbsoluta, rutaRelativa);

        // Guardar en disco
        try
        {
            using var stream = new FileStream(
                rutaCompletaDestino,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 64 * 1024,
                useAsync: true);

            await file.CopyToAsync(stream);
        }
        catch (Exception ex)
        {
            return (null, $"Error al guardar el archivo en disco: {ex.Message}");
        }

        // Registrar en BD
        var archivo = new Archivo
        {
            PacienteId = pacienteId,
            ConsultaId = consultaId,
            NombreOriginal = Path.GetFileName(file.FileName),
            NombreAlmacenado = nombreAlmacenado,
            RutaRelativa = rutaRelativa,
            TipoMime = contentType,
            TamanoBytes = file.Length,
            Descripcion = descripcion?.Trim(),
            FechaSubida = ahora,
            UsuarioSubidaId = usuarioId
        };

        _db.Archivos.Add(archivo);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Si falla la BD, borrar el archivo físico
            try { File.Delete(rutaCompletaDestino); } catch { /* ignorar */ }
            return (null, $"Error al registrar en base de datos: {ex.Message}");
        }

        return (await ObtenerAsync(archivo.Id), null);
    }


    // ELIMINAR (borrado físico + registro DB)
    public async Task<(bool ok, string? error)> EliminarAsync(int id)
    {
        var archivo = await _db.Archivos.FirstOrDefaultAsync(a => a.Id == id);
        if (archivo == null)
            return (false, "Archivo no encontrado.");

        var rutaCompleta = Path.Combine(_rutaBaseAbsoluta, archivo.RutaRelativa);

        // Borrar registro
        _db.Archivos.Remove(archivo);
        await _db.SaveChangesAsync();

        // Borrar archivo
        try
        {
            if (File.Exists(rutaCompleta))
                File.Delete(rutaCompleta);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Advertencia: no se pudo borrar el archivo físico: {ex.Message}");
        }

        return (true, null);
    }


    private static ArchivoDto Mapear(Archivo a) => new()
    {
        Id = a.Id,
        PacienteId = a.PacienteId,
        PacienteNombre = $"{a.Paciente.Nombres} {a.Paciente.Apellidos}".Trim(),
        ConsultaId = a.ConsultaId,
        ConsultaFecha = a.Consulta?.Fecha,
        NombreOriginal = a.NombreOriginal,
        TipoMime = a.TipoMime,
        TamanoBytes = a.TamanoBytes,
        TamanoLegible = FormatearTamano(a.TamanoBytes),
        Descripcion = a.Descripcion,
        FechaSubida = a.FechaSubida,
        UsuarioSubidaId = a.UsuarioSubidaId,
        UsuarioSubidaNombre = a.UsuarioSubida.NombreCompleto
    };

    private static string FormatearTamano(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        if (bytes < 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
        return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
    }
}