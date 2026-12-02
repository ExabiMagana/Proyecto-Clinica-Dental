using System.Data;
using System.Text;
using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Data;

public static class DemoSeeder
{
    public static async Task CargarAsync(IServiceProvider servicios, IConfiguration configuracion, string raiz)
    {
        using var alcance = servicios.CreateScope();
        var db = alcance.ServiceProvider.GetRequiredService<ClinicaDentalDbContext>();
        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var odontologo = await db.Usuarios
            .Where(u => u.Activo && (u.Rol.Nombre == "Odontologo" || u.Rol.Nombre == "Administrador"))
            .OrderByDescending(u => u.Rol.Nombre == "Odontologo")
            .ThenBy(u => u.Id)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync()
            ?? throw new InvalidOperationException("Se necesita un odontólogo o administrador activo para asociar los registros de demostración.");

        var casos = new[]
        {
            new Caso("DEMO-001", "Elena", "Muestra", 'F', 31, "Control preventivo", "Acumulación de placa", 1, 3, "16", 3, 35),
            new Caso("DEMO-002", "Mateo", "Ejemplo", 'M', 42, "Sensibilidad al frío", "Caries en pieza 26", 4, 2, "26", 2, 60),
            new Caso("DEMO-003", "Lucía", "Demostración", 'F', 26, "Revisión de restauración", "Restauración por revisar", 5, 1, "36", 7, 120)
        };

        var hoy = DateTime.Today;
        var carpeta = Path.Combine(raiz, configuracion["Archivos:RutaBase"] ?? "uploads", "demo");
        var creados = 0;
        for (var indice = 0; indice < casos.Length; indice++)
        {
            var caso = casos[indice];
            if (await db.Pacientes.AnyAsync(p => p.Documento == caso.Documento))
                continue;

            var fecha = hoy.AddDays(-indice * 2).AddHours(9 + indice);
            var paciente = new Paciente
            {
                Documento = caso.Documento,
                Nombres = caso.Nombre,
                Apellidos = caso.Apellido + " (Demo)",
                Sexo = caso.Sexo,
                FechaNacimiento = hoy.AddYears(-caso.Edad),
                FechaCreacion = fecha,
                Observaciones = "Paciente ficticio para demostración."
            };
            paciente.HistoriaMedica = new HistoriaMedica
            {
                FechaActualizacion = fecha,
                ObservacionesGenerales = "Respuestas simuladas para mostrar el expediente.",
                Respuestas = new List<HistoriaMedicaRespuesta>
                {
                    new() { PreguntaId = 1, Valor = "Sin alergias declaradas en este caso ficticio.", FechaRegistro = fecha },
                    new() { PreguntaId = 2, Valor = "No", FechaRegistro = fecha },
                    new() { PreguntaId = 3, Valor = "No", FechaRegistro = fecha }
                }
            };

            var cita = CrearCita(odontologo, fecha, caso.Motivo, 3);
            paciente.Citas.Add(cita);
            paciente.Citas.Add(CrearCita(odontologo, hoy.AddDays(indice).AddHours(14 + indice), "Seguimiento de demostración", indice == 0 ? 2 : 1));

            var consulta = new Consulta
            {
                Cita = cita,
                OdontologoId = odontologo,
                Fecha = fecha,
                MotivoConsulta = caso.Motivo,
                Diagnostico = caso.Diagnostico,
                Observaciones = "Consulta ficticia para demostración."
            };
            paciente.Consultas.Add(consulta);
            paciente.Tratamientos.Add(new Tratamiento
            {
                Consulta = consulta,
                TipoTratamientoId = caso.Tipo,
                EstadoTratamientoId = caso.Estado,
                NumeroDiente = caso.Diente,
                Descripcion = caso.Motivo,
                FechaInicio = fecha,
                FechaEstimadaFin = fecha.AddDays(14),
                FechaFinReal = caso.Estado == 3 ? fecha : null,
                Costo = caso.Costo
            });

            paciente.Odontogramas.Add(CrearOdontograma(odontologo, fecha.AddMinutes(-15), caso, false));
            paciente.Odontogramas.Add(CrearOdontograma(odontologo, fecha, caso, true));

            var nombreArchivo = caso.Documento.ToLowerInvariant() + "-nota.txt";
            var contenido = Encoding.UTF8.GetBytes($"Documento ficticio de demostración\n{caso.Documento}\n{caso.Motivo}\n{caso.Diagnostico}\n");
            Directory.CreateDirectory(carpeta);
            try
            {
                await using var archivo = new FileStream(Path.Combine(carpeta, nombreArchivo), FileMode.CreateNew);
                await archivo.WriteAsync(contenido);
            }
            catch (IOException) when (File.Exists(Path.Combine(carpeta, nombreArchivo)))
            {
                // Permite reintentar si una ejecución anterior dejó el archivo de demostración.
                var existente = await File.ReadAllBytesAsync(Path.Combine(carpeta, nombreArchivo));
                if (!existente.AsSpan().SequenceEqual(contenido))
                    throw;
            }
            paciente.Archivos.Add(new Archivo
            {
                Consulta = consulta,
                NombreOriginal = nombreArchivo,
                NombreAlmacenado = nombreArchivo,
                RutaRelativa = "demo/" + nombreArchivo,
                TipoMime = "text/plain",
                TamanoBytes = contenido.Length,
                Descripcion = "Nota ficticia descargable.",
                FechaSubida = fecha,
                UsuarioSubidaId = odontologo
            });

            db.Pacientes.Add(paciente);
            creados++;
        }

        await db.SaveChangesAsync();
        await transaccion.CommitAsync();
        Console.WriteLine($"Pacientes de demostración agregados: {creados}.");
    }

    private static Cita CrearCita(int odontologo, DateTime fecha, string motivo, int estado) => new()
    {
        OdontologoId = odontologo,
        FechaHoraInicio = fecha,
        FechaHoraFin = fecha.AddMinutes(30),
        Motivo = motivo,
        EstadoCitaId = estado
    };

    private static Odontograma CrearOdontograma(int odontologo, DateTime fecha, Caso caso, bool actual)
    {
        var odontograma = new Odontograma
        {
            OdontologoId = odontologo,
            Fecha = fecha,
            EsActual = actual,
            Observaciones = actual ? "Revisión ficticia de seguimiento." : "Versión ficticia inicial."
        };
        for (var cuadrante = 1; cuadrante <= 4; cuadrante++)
        {
            for (var posicion = 1; posicion <= 8; posicion++)
            {
                var numero = $"{cuadrante}{posicion}";
                odontograma.Detalles.Add(new OdontogramaDetalle
                {
                    NumeroDiente = numero,
                    EstadoDentalId = actual && numero == caso.Diente ? caso.EstadoDental : 1
                });
            }
        }
        return odontograma;
    }

    private sealed record Caso(string Documento, string Nombre, string Apellido, char Sexo, int Edad,
        string Motivo, string Diagnostico, int Tipo, int Estado, string Diente, int EstadoDental, decimal Costo);
}
