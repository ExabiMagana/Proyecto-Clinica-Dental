using System.Data;
using System.Text;
using System.Text.Json;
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
            new Caso("DEMO-001", "Elena Marisol", "Quintanilla Rivas", 'F', 31, "Sangrado ocasional al cepillarse", "Inflamación gingival localizada y placa visible", 1, 3, "16", 3, 35,
                "Refiere sangrado leve desde hace dos semanas y última limpieza hace un año.", "Registro de placa y limpieza profesional.", "Revisar el sangrado en el siguiente control.", "María Isabel Rivas"),
            new Caso("DEMO-002", "Mateo Andrés", "Herrera López", 'M', 42, "Sensibilidad al frío en molar superior izquierdo", "Lesión de caries oclusal en pieza 26", 4, 2, "26", 2, 60,
                "Refiere sensibilidad breve al tomar bebidas frías. Sin dolor espontáneo referido.", "Evaluación de la pieza 26 y registro de la lesión.", "Completar el tratamiento restaurador y reevaluar la sensibilidad.", "Daniel Herrera"),
            new Caso("DEMO-003", "Lucía Sofía", "Campos Molina", 'F', 8, "Molestia al masticar en molar inferior izquierdo", "Restauración anterior deteriorada en pieza temporal 75", 5, 1, "75", 11, 120,
                "Acude con su madre, quien refiere molestia durante la masticación.", "Control clínico y actualización del odontograma infantil.", "Reevaluar la pieza 75 en una cita de seguimiento.", "Verónica Molina")
        };

        var hoy = DateTime.Today;
        var carpeta = Path.Combine(raiz, configuracion["Archivos:RutaBase"] ?? "uploads", "demo");
        var creados = 0;
        var actualizados = 0;
        var actualizar = configuracion.GetValue<bool>("Demo:Actualizar");
        for (var indice = 0; indice < casos.Length; indice++)
        {
            var caso = casos[indice];
            var existente = await db.Pacientes.FirstOrDefaultAsync(p => p.Documento == caso.Documento);
            if (existente is not null)
            {
                if (actualizar && existente.Observaciones == "Paciente ficticio para demostración.")
                {
                    AplicarIdentidad(existente, caso);
                    var historia = await db.HistoriasMedicas.FirstOrDefaultAsync(h => h.PacienteId == existente.Id);
                    if (historia is not null) historia.ObservacionesGenerales = CrearFicha(caso);
                    var consultaGuardada = await db.Consultas.Where(c => c.PacienteId == existente.Id)
                        .OrderByDescending(c => c.Fecha).FirstOrDefaultAsync();
                    if (consultaGuardada is not null) AplicarConsulta(consultaGuardada, caso);
                    var tratamiento = await db.Tratamientos.FirstOrDefaultAsync(t => t.PacienteId == existente.Id && t.NumeroDiente == caso.Diente);
                    if (tratamiento is not null) tratamiento.Descripcion = caso.Plan;
                    actualizados++;
                }
                continue;
            }
            if (actualizar) continue;

            var fecha = hoy.AddDays(-indice).AddHours(9 + indice);
            var anterior = fecha.AddDays(-28 - indice * 12);
            var paciente = new Paciente
            {
                Documento = caso.Documento,
                Nombres = caso.Nombre,
                Apellidos = caso.Apellido,
                Sexo = caso.Sexo,
                FechaNacimiento = hoy.AddYears(-caso.Edad),
                FechaCreacion = anterior,
                Telefono = $"0000-010{indice}",
                Email = $"{caso.Documento.ToLowerInvariant()}@example.invalid",
                Direccion = $"Dirección ficticia {indice + 1}, El Salvador",
                ContactoEmergenciaNombre = caso.Responsable,
                ContactoEmergenciaTelefono = $"0000-020{indice}",
                Observaciones = "Paciente ficticio para demostración."
            };
            paciente.HistoriaMedica = new HistoriaMedica
            {
                FechaActualizacion = fecha,
                ObservacionesGenerales = CrearFicha(caso),
                Respuestas = new List<HistoriaMedicaRespuesta>
                {
                    new() { PreguntaId = 1, Valor = "Sin alergias declaradas en este caso ficticio.", FechaRegistro = fecha },
                    new() { PreguntaId = 2, Valor = "No", FechaRegistro = fecha },
                    new() { PreguntaId = 3, Valor = "No", FechaRegistro = fecha }
                }
            };
            AplicarIdentidad(paciente, caso);

            var cita = CrearCita(odontologo, fecha, caso.Motivo, 3);
            var citaAnterior = CrearCita(odontologo, anterior, "Evaluación inicial", 3);
            paciente.Citas.Add(cita);
            paciente.Citas.Add(citaAnterior);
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
            AplicarConsulta(consulta, caso);
            paciente.Consultas.Add(consulta);
            paciente.Consultas.Add(new Consulta
            {
                Cita = citaAnterior,
                OdontologoId = odontologo,
                Fecha = anterior,
                MotivoConsulta = "Evaluación inicial",
                Diagnostico = "Registro preliminar ficticio.",
                ProcedimientosRealizados = "Revisión inicial de demostración.",
                Recomendaciones = "Programar revisión.",
                Observaciones = "Consulta inicial de demostración."
            });
            paciente.Tratamientos.Add(new Tratamiento
            {
                Consulta = consulta,
                TipoTratamientoId = caso.Tipo,
                EstadoTratamientoId = caso.Estado,
                NumeroDiente = caso.Diente,
                Descripcion = caso.Plan,
                FechaInicio = fecha,
                FechaEstimadaFin = fecha.AddDays(14),
                FechaFinReal = caso.Estado == 3 ? fecha : null,
                Costo = caso.Costo
            });

            paciente.Odontogramas.Add(CrearOdontograma(odontologo, anterior, caso, 1, null, false));
            paciente.Odontogramas.Add(CrearOdontograma(odontologo, fecha.AddMinutes(-15), caso, 2, "caries", false));
            paciente.Odontogramas.Add(CrearOdontograma(odontologo, fecha, caso, caso.EstadoDental,
                indice == 0 ? "filling_good" : indice == 1 ? "caries" : "crown_indicated", true));

            var nombreArchivo = caso.Documento.ToLowerInvariant() + "-ficha-v3.txt";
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
                var contenidoExistente = await File.ReadAllBytesAsync(Path.Combine(carpeta, nombreArchivo));
                if (!contenidoExistente.AsSpan().SequenceEqual(contenido))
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
        if (actualizar) Console.WriteLine($"Pacientes de demostración actualizados: {actualizados}.");
    }

    private static void AplicarIdentidad(Paciente paciente, Caso caso)
    {
        paciente.Nombres = caso.Nombre;
        paciente.Apellidos = caso.Apellido;
        paciente.Direccion = "Santa Ana, El Salvador";
        paciente.ContactoEmergenciaNombre = caso.Responsable;
    }

    private static string CrearFicha(Caso caso) => "@ficha:v1:" + JsonSerializer.Serialize(new
    {
        Nota = caso.Antecedente,
        Ficha = new
        {
            Motivo = caso.Motivo, ExamenExtraoral = "Sin asimetrías evidentes en la revisión.",
            ExamenOral = caso.Diagnostico, Higiene = caso.Edad < 18 ? "Buena" : "Regular",
            Diagnostico = caso.Diagnostico, Plan = caso.Plan, Observaciones = "Caso simulado."
        }
    });

    private static void AplicarConsulta(Consulta consulta, Caso caso)
    {
        consulta.MotivoConsulta = caso.Motivo;
        consulta.Diagnostico = caso.Diagnostico;
        consulta.ProcedimientosRealizados = caso.Procedimiento;
        consulta.Recomendaciones = caso.Plan;
        consulta.Observaciones = caso.Antecedente;
    }

    private static Cita CrearCita(int odontologo, DateTime fecha, string motivo, int estado) => new()
    {
        OdontologoId = odontologo,
        FechaHoraInicio = fecha,
        FechaHoraFin = fecha.AddMinutes(30),
        Motivo = motivo,
        EstadoCitaId = estado
    };

    private static Odontograma CrearOdontograma(int odontologo, DateTime fecha, Caso caso, int estado, string? marca, bool actual)
    {
        var odontograma = new Odontograma
        {
            OdontologoId = odontologo,
            Fecha = fecha,
            EsActual = actual,
            Observaciones = actual ? "Revisión ficticia de seguimiento." : "Versión ficticia inicial."
        };
        var temporal = caso.Edad < 18;
        for (var cuadrante = temporal ? 5 : 1; cuadrante <= (temporal ? 8 : 4); cuadrante++)
        {
            for (var posicion = 1; posicion <= (temporal ? 5 : 8); posicion++)
            {
                var numero = $"{cuadrante}{posicion}";
                odontograma.Detalles.Add(new OdontogramaDetalle
                {
                    NumeroDiente = numero,
                    EstadoDentalId = numero == caso.Diente ? estado : 1,
                    Observacion = numero == caso.Diente && marca is not null
                        ? "@odontograma:v2:" + JsonSerializer.Serialize(new object?[]
                        {
                            null, null,
                            marca == "crown_indicated" ? new Dictionary<string, string>() : new Dictionary<string, string> { ["O"] = marca },
                            "Marca de demostración", marca == "crown_indicated" ? new[] { marca } : Array.Empty<string>(),
                            Array.Empty<object>(), null
                        })
                        : null
                });
            }
        }
        return odontograma;
    }

    private sealed record Caso(string Documento, string Nombre, string Apellido, char Sexo, int Edad,
        string Motivo, string Diagnostico, int Tipo, int Estado, string Diente, int EstadoDental, decimal Costo,
        string Antecedente, string Procedimiento, string Plan, string Responsable);
}
