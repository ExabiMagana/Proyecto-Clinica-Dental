using ClinicaDentalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDentalAPI.Data;

public class ClinicaDentalDbContext : DbContext
{
    public ClinicaDentalDbContext(DbContextOptions<ClinicaDentalDbContext> options)
        : base(options) { }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<CatalogoPreguntaMedica> CatalogoPreguntasMedicas => Set<CatalogoPreguntaMedica>();
    public DbSet<HistoriaMedica> HistoriasMedicas => Set<HistoriaMedica>();
    public DbSet<HistoriaMedicaRespuesta> HistoriaMedicaRespuestas => Set<HistoriaMedicaRespuesta>();

    public DbSet<EstadoCita> EstadosCita => Set<EstadoCita>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    public DbSet<EstadoDental> EstadosDentales => Set<EstadoDental>();
    public DbSet<Odontograma> Odontogramas => Set<Odontograma>();
    public DbSet<OdontogramaDetalle> OdontogramaDetalles => Set<OdontogramaDetalle>();

    public DbSet<TipoTratamiento> TiposTratamiento => Set<TipoTratamiento>();
    public DbSet<EstadoTratamiento> EstadosTratamiento => Set<EstadoTratamiento>();
    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();

    public DbSet<Archivo> Archivos => Set<Archivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roles");
            e.HasIndex(r => r.Nombre).IsUnique();
            e.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            e.Property(r => r.Descripcion).HasMaxLength(200);
        });


        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasIndex(u => u.NombreUsuario).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
            e.Property(u => u.NombreCompleto).HasMaxLength(150).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();

            e.HasOne(u => u.Rol)
             .WithMany(r => r.Usuarios)
             .HasForeignKey(u => u.RolId)
             .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<Paciente>(e =>
        {
            e.ToTable("Pacientes");
            e.HasIndex(p => p.Documento).IsUnique().HasFilter("[Documento] IS NOT NULL");
            e.Property(p => p.Nombres).HasMaxLength(100).IsRequired();
            e.Property(p => p.Apellidos).HasMaxLength(100).IsRequired();
            e.Property(p => p.Documento).HasMaxLength(30);
            e.Property(p => p.Sexo).HasColumnType("char(1)").IsRequired();
            e.Property(p => p.Telefono).HasMaxLength(30);
            e.Property(p => p.Email).HasMaxLength(150);
            e.Property(p => p.Direccion).HasMaxLength(300);
            e.Property(p => p.ContactoEmergenciaNombre).HasMaxLength(150);
            e.Property(p => p.ContactoEmergenciaTelefono).HasMaxLength(30);
        });


        modelBuilder.Entity<CatalogoPreguntaMedica>(e =>
        {
            e.ToTable("CatalogoPreguntasMedicas");
            e.Property(p => p.Pregunta).HasMaxLength(200).IsRequired();
            e.Property(p => p.Categoria).HasMaxLength(100).IsRequired();
            e.Property(p => p.TipoRespuesta).HasMaxLength(20).IsRequired();
        });

        
        modelBuilder.Entity<HistoriaMedica>(e =>
        {
            e.ToTable("HistoriasMedicas");
            e.HasIndex(h => h.PacienteId).IsUnique();

            e.HasOne(h => h.Paciente)
             .WithOne(p => p.HistoriaMedica)
             .HasForeignKey<HistoriaMedica>(h => h.PacienteId)
             .OnDelete(DeleteBehavior.Cascade);
        });

   
        modelBuilder.Entity<HistoriaMedicaRespuesta>(e =>
        {
            e.ToTable("HistoriaMedicaRespuestas");
            e.HasIndex(r => new { r.HistoriaMedicaId, r.PreguntaId }).IsUnique();

            e.HasOne(r => r.HistoriaMedica)
             .WithMany(h => h.Respuestas)
             .HasForeignKey(r => r.HistoriaMedicaId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(r => r.Pregunta)
             .WithMany(p => p.Respuestas)
             .HasForeignKey(r => r.PreguntaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

 
        modelBuilder.Entity<EstadoCita>(e =>
        {
            e.ToTable("EstadosCita");
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
        });


        modelBuilder.Entity<Cita>(e =>
        {
            e.ToTable("Citas");
            e.HasIndex(c => c.FechaHoraInicio);

            e.HasOne(c => c.Paciente)
             .WithMany(p => p.Citas)
             .HasForeignKey(c => c.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.Odontologo)
             .WithMany()
             .HasForeignKey(c => c.OdontologoId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.EstadoCita)
             .WithMany(s => s.Citas)
             .HasForeignKey(c => c.EstadoCitaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

      
        modelBuilder.Entity<Consulta>(e =>
        {
            e.ToTable("Consultas");
            e.HasIndex(c => c.Fecha);

            e.HasOne(c => c.Paciente)
             .WithMany(p => p.Consultas)
             .HasForeignKey(c => c.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.Cita)
             .WithMany(ci => ci.Consultas)
             .HasForeignKey(c => c.CitaId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(c => c.Odontologo)
             .WithMany()
             .HasForeignKey(c => c.OdontologoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

       
        modelBuilder.Entity<EstadoDental>(e =>
        {
            e.ToTable("EstadosDentales");
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.Property(x => x.Color).HasMaxLength(10).IsRequired();
        });


        modelBuilder.Entity<Odontograma>(e =>
        {
            e.ToTable("Odontogramas");
            e.HasIndex(o => o.Fecha);
            e.HasIndex(o => o.PacienteId)
             .IsUnique()
             .HasFilter("[EsActual] = 1")
             .HasDatabaseName("IX_Odontogramas_PacienteActual");

            e.HasOne(o => o.Paciente)
             .WithMany(p => p.Odontogramas)
             .HasForeignKey(o => o.PacienteId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(o => o.Odontologo)
             .WithMany()
             .HasForeignKey(o => o.OdontologoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

   
        modelBuilder.Entity<OdontogramaDetalle>(e =>
        {
            e.ToTable("OdontogramaDetalles");
            e.Property(d => d.NumeroDiente).HasMaxLength(2).IsRequired();
            e.HasIndex(d => new { d.OdontogramaId, d.NumeroDiente }).IsUnique();

            e.HasOne(d => d.Odontograma)
             .WithMany(o => o.Detalles)
             .HasForeignKey(d => d.OdontogramaId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(d => d.EstadoDental)
             .WithMany(s => s.Detalles)
             .HasForeignKey(d => d.EstadoDentalId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        
        modelBuilder.Entity<TipoTratamiento>(e =>
        {
            e.ToTable("TiposTratamiento");
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        });


        modelBuilder.Entity<EstadoTratamiento>(e =>
        {
            e.ToTable("EstadosTratamiento");
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
        });


        modelBuilder.Entity<Tratamiento>(e =>
        {
            e.ToTable("Tratamientos");
            e.Property(t => t.NumeroDiente).HasMaxLength(2);
            e.Property(t => t.Costo).HasColumnType("decimal(10,2)");

            e.HasOne(t => t.Paciente)
             .WithMany(p => p.Tratamientos)
             .HasForeignKey(t => t.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Consulta)
             .WithMany(c => c.Tratamientos)
             .HasForeignKey(t => t.ConsultaId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(t => t.TipoTratamiento)
             .WithMany(tt => tt.Tratamientos)
             .HasForeignKey(t => t.TipoTratamientoId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.EstadoTratamiento)
             .WithMany(et => et.Tratamientos)
             .HasForeignKey(t => t.EstadoTratamientoId)
             .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<Archivo>(e =>
        {
            e.ToTable("Archivos");
            e.Property(a => a.NombreOriginal).HasMaxLength(255).IsRequired();
            e.Property(a => a.NombreAlmacenado).HasMaxLength(255).IsRequired();
            e.Property(a => a.RutaRelativa).HasMaxLength(300).IsRequired();
            e.Property(a => a.TipoMime).HasMaxLength(100).IsRequired();
            e.Property(a => a.Descripcion).HasMaxLength(300);

            e.HasOne(a => a.Paciente)
             .WithMany(p => p.Archivos)
             .HasForeignKey(a => a.PacienteId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(a => a.Consulta)
             .WithMany(c => c.Archivos)
             .HasForeignKey(a => a.ConsultaId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(a => a.UsuarioSubida)
             .WithMany()
             .HasForeignKey(a => a.UsuarioSubidaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

     
        //Datos iniciales
        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, Nombre = "Administrador", Descripcion = "Acceso total al sistema" },
            new Rol { Id = 2, Nombre = "Odontologo", Descripcion = "Acceso clínico" },
            new Rol { Id = 3, Nombre = "Asistente", Descripcion = "Acceso administrativo" }
        );

        modelBuilder.Entity<EstadoCita>().HasData(
            new EstadoCita { Id = 1, Nombre = "Programada" },
            new EstadoCita { Id = 2, Nombre = "Confirmada" },
            new EstadoCita { Id = 3, Nombre = "Atendida" },
            new EstadoCita { Id = 4, Nombre = "Cancelada" },
            new EstadoCita { Id = 5, Nombre = "NoAsistio" }
        );

        modelBuilder.Entity<EstadoDental>().HasData(
            new EstadoDental { Id = 1, Nombre = "Sano", Color = "#FFFFFF" },
            new EstadoDental { Id = 2, Nombre = "Caries", Color = "#E53935" },
            new EstadoDental { Id = 3, Nombre = "Restaurado", Color = "#1E88E5" },
            new EstadoDental { Id = 4, Nombre = "Ausente", Color = "#9E9E9E" },
            new EstadoDental { Id = 5, Nombre = "ExtraccionIndicada", Color = "#FB8C00" },
            new EstadoDental { Id = 6, Nombre = "Protesis", Color = "#8E24AA" },
            new EstadoDental { Id = 7, Nombre = "Corona", Color = "#FDD835" },
            new EstadoDental { Id = 8, Nombre = "TratamientoPendiente", Color = "#43A047" },
            new EstadoDental { Id = 9, Nombre = "EndodonciaIndicada", Color = "#E53935" },
            new EstadoDental { Id = 10, Nombre = "EndodonciaRealizada", Color = "#1E88E5" },
            new EstadoDental { Id = 11, Nombre = "CoronaIndicada", Color = "#E53935" },
            new EstadoDental { Id = 12, Nombre = "CoronaRealizada", Color = "#1E88E5" },
            new EstadoDental { Id = 13, Nombre = "Absceso", Color = "#E53935" },
            new EstadoDental { Id = 14, Nombre = "ProtesisFijaIndicada", Color = "#E53935" },
            new EstadoDental { Id = 15, Nombre = "ProtesisFijaRealizada", Color = "#1E88E5" },
            new EstadoDental { Id = 16, Nombre = "ProtesisRemovibleIndicada", Color = "#E53935" },
            new EstadoDental { Id = 17, Nombre = "ProtesisRemovibleRealizada", Color = "#1E88E5" },
            new EstadoDental { Id = 18, Nombre = "PadecimientoPersonalizado", Color = "#F9A825" }
        );

        modelBuilder.Entity<TipoTratamiento>().HasData(
            new TipoTratamiento { Id = 1, Nombre = "Limpieza" },
            new TipoTratamiento { Id = 2, Nombre = "Endodoncia" },
            new TipoTratamiento { Id = 3, Nombre = "Extraccion" },
            new TipoTratamiento { Id = 4, Nombre = "Resina" },
            new TipoTratamiento { Id = 5, Nombre = "Corona" },
            new TipoTratamiento { Id = 6, Nombre = "Blanqueamiento" },
            new TipoTratamiento { Id = 7, Nombre = "Ortodoncia" },
            new TipoTratamiento { Id = 8, Nombre = "Implante" }
        );

        modelBuilder.Entity<EstadoTratamiento>().HasData(
            new EstadoTratamiento { Id = 1, Nombre = "Pendiente" },
            new EstadoTratamiento { Id = 2, Nombre = "EnProceso" },
            new EstadoTratamiento { Id = 3, Nombre = "Completado" },
            new EstadoTratamiento { Id = 4, Nombre = "Cancelado" }
        );

        modelBuilder.Entity<CatalogoPreguntaMedica>().HasData(
            new CatalogoPreguntaMedica { Id = 1, Pregunta = "¿Es alérgico a algún medicamento?", Categoria = "Alergias", TipoRespuesta = "Texto", Orden = 1 },
            new CatalogoPreguntaMedica { Id = 2, Pregunta = "¿Es alérgico a la penicilina?", Categoria = "Alergias", TipoRespuesta = "SiNo", Orden = 2 },
            new CatalogoPreguntaMedica { Id = 3, Pregunta = "¿Es alérgico a la anestesia local?", Categoria = "Alergias", TipoRespuesta = "SiNo", Orden = 3 },
            new CatalogoPreguntaMedica { Id = 4, Pregunta = "¿Padece diabetes?", Categoria = "Endocrino", TipoRespuesta = "SiNo", Orden = 4 },
            new CatalogoPreguntaMedica { Id = 5, Pregunta = "¿Padece problemas de tiroides?", Categoria = "Endocrino", TipoRespuesta = "SiNo", Orden = 5 },
            new CatalogoPreguntaMedica { Id = 6, Pregunta = "¿Padece problemas cardíacos?", Categoria = "Cardiovascular", TipoRespuesta = "SiNo", Orden = 6 },
            new CatalogoPreguntaMedica { Id = 7, Pregunta = "¿Toma medicamentos para la presión arterial?", Categoria = "Cardiovascular", TipoRespuesta = "SiNo", Orden = 7 },
            new CatalogoPreguntaMedica { Id = 8, Pregunta = "¿Ha tenido infarto o cirugía cardíaca?", Categoria = "Cardiovascular", TipoRespuesta = "SiNo", Orden = 8 },
            new CatalogoPreguntaMedica { Id = 9, Pregunta = "¿Padece problemas renales?", Categoria = "Renal", TipoRespuesta = "SiNo", Orden = 9 },
            new CatalogoPreguntaMedica { Id = 10, Pregunta = "¿Padece problemas hepáticos?", Categoria = "Hepatico", TipoRespuesta = "SiNo", Orden = 10 },
            new CatalogoPreguntaMedica { Id = 11, Pregunta = "¿Padece úlceras gástricas?", Categoria = "Gastrointestinal", TipoRespuesta = "SiNo", Orden = 11 },
            new CatalogoPreguntaMedica { Id = 12, Pregunta = "¿Ha tenido convulsiones o epilepsia?", Categoria = "Neurologico", TipoRespuesta = "SiNo", Orden = 12 },
            new CatalogoPreguntaMedica { Id = 13, Pregunta = "¿Padece problemas respiratorios (asma, EPOC)?", Categoria = "Respiratorio", TipoRespuesta = "SiNo", Orden = 13 },
            new CatalogoPreguntaMedica { Id = 14, Pregunta = "¿Fuma actualmente?", Categoria = "Habitos", TipoRespuesta = "SiNo", Orden = 14 },
            new CatalogoPreguntaMedica { Id = 15, Pregunta = "¿Consume bebidas alcohólicas con frecuencia?", Categoria = "Habitos", TipoRespuesta = "SiNo", Orden = 15 },
            new CatalogoPreguntaMedica { Id = 16, Pregunta = "¿Está embarazada actualmente?", Categoria = "Ginecologico", TipoRespuesta = "SiNo", Orden = 16 },
            new CatalogoPreguntaMedica { Id = 17, Pregunta = "¿Semanas de embarazo?", Categoria = "Ginecologico", TipoRespuesta = "Numero", Orden = 17 },
            new CatalogoPreguntaMedica { Id = 18, Pregunta = "¿Ha tenido cirugías anteriores? Especifique.", Categoria = "Quirurgico", TipoRespuesta = "Texto", Orden = 18 },
            new CatalogoPreguntaMedica { Id = 19, Pregunta = "¿Toma algún medicamento actualmente? Especifique.", Categoria = "Medicamentos", TipoRespuesta = "Texto", Orden = 19 },
            new CatalogoPreguntaMedica { Id = 20, Pregunta = "¿Ha presentado sangrado excesivo en procedimientos previos?", Categoria = "Hematologico", TipoRespuesta = "SiNo", Orden = 20 }
        );
    }
}