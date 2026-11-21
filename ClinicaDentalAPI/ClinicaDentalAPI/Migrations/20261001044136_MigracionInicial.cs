using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicaDentalAPI.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatalogoPreguntasMedicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pregunta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoRespuesta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoPreguntasMedicas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCita",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCita", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosDentales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosDentales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosTratamiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sexo = table.Column<string>(type: "char(1)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ContactoEmergenciaNombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ContactoEmergenciaTelefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pacientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTratamiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistoriasMedicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    ObservacionesGenerales = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriasMedicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriasMedicas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UltimoAcceso = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistoriaMedicaRespuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HistoriaMedicaId = table.Column<int>(type: "int", nullable: false),
                    PreguntaId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriaMedicaRespuestas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriaMedicaRespuestas_CatalogoPreguntasMedicas_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "CatalogoPreguntasMedicas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoriaMedicaRespuestas_HistoriasMedicas_HistoriaMedicaId",
                        column: x => x.HistoriaMedicaId,
                        principalTable: "HistoriasMedicas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    OdontologoId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaHoraFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoCitaId = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_EstadosCita_EstadoCitaId",
                        column: x => x.EstadoCitaId,
                        principalTable: "EstadosCita",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Usuarios_OdontologoId",
                        column: x => x.OdontologoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Odontogramas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    OdontologoId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsActual = table.Column<bool>(type: "bit", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odontogramas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odontogramas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Odontogramas_Usuarios_OdontologoId",
                        column: x => x.OdontologoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    CitaId = table.Column<int>(type: "int", nullable: true),
                    OdontologoId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MotivoConsulta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcedimientosRealizados = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recomendaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Medicamentos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultas_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Consultas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consultas_Usuarios_OdontologoId",
                        column: x => x.OdontologoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OdontogramaDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdontogramaId = table.Column<int>(type: "int", nullable: false),
                    NumeroDiente = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    EstadoDentalId = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdontogramaDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OdontogramaDetalles_EstadosDentales_EstadoDentalId",
                        column: x => x.EstadoDentalId,
                        principalTable: "EstadosDentales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OdontogramaDetalles_Odontogramas_OdontogramaId",
                        column: x => x.OdontogramaId,
                        principalTable: "Odontogramas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Archivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    ConsultaId = table.Column<int>(type: "int", nullable: true),
                    NombreOriginal = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NombreAlmacenado = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RutaRelativa = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TipoMime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FechaSubida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioSubidaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Archivos_Consultas_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Archivos_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Archivos_Usuarios_UsuarioSubidaId",
                        column: x => x.UsuarioSubidaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tratamientos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    ConsultaId = table.Column<int>(type: "int", nullable: true),
                    TipoTratamientoId = table.Column<int>(type: "int", nullable: false),
                    EstadoTratamientoId = table.Column<int>(type: "int", nullable: false),
                    NumeroDiente = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEstimadaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaFinReal = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Costo = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tratamientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tratamientos_Consultas_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Tratamientos_EstadosTratamiento_EstadoTratamientoId",
                        column: x => x.EstadoTratamientoId,
                        principalTable: "EstadosTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tratamientos_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tratamientos_TiposTratamiento_TipoTratamientoId",
                        column: x => x.TipoTratamientoId,
                        principalTable: "TiposTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CatalogoPreguntasMedicas",
                columns: new[] { "Id", "Activo", "Categoria", "Orden", "Pregunta", "TipoRespuesta" },
                values: new object[,]
                {
                    { 1, true, "Alergias", 1, "¿Es alérgico a algún medicamento?", "Texto" },
                    { 2, true, "Alergias", 2, "¿Es alérgico a la penicilina?", "SiNo" },
                    { 3, true, "Alergias", 3, "¿Es alérgico a la anestesia local?", "SiNo" },
                    { 4, true, "Endocrino", 4, "¿Padece diabetes?", "SiNo" },
                    { 5, true, "Endocrino", 5, "¿Padece problemas de tiroides?", "SiNo" },
                    { 6, true, "Cardiovascular", 6, "¿Padece problemas cardíacos?", "SiNo" },
                    { 7, true, "Cardiovascular", 7, "¿Toma medicamentos para la presión arterial?", "SiNo" },
                    { 8, true, "Cardiovascular", 8, "¿Ha tenido infarto o cirugía cardíaca?", "SiNo" },
                    { 9, true, "Renal", 9, "¿Padece problemas renales?", "SiNo" },
                    { 10, true, "Hepatico", 10, "¿Padece problemas hepáticos?", "SiNo" },
                    { 11, true, "Gastrointestinal", 11, "¿Padece úlceras gástricas?", "SiNo" },
                    { 12, true, "Neurologico", 12, "¿Ha tenido convulsiones o epilepsia?", "SiNo" },
                    { 13, true, "Respiratorio", 13, "¿Padece problemas respiratorios (asma, EPOC)?", "SiNo" },
                    { 14, true, "Habitos", 14, "¿Fuma actualmente?", "SiNo" },
                    { 15, true, "Habitos", 15, "¿Consume bebidas alcohólicas con frecuencia?", "SiNo" },
                    { 16, true, "Ginecologico", 16, "¿Está embarazada actualmente?", "SiNo" },
                    { 17, true, "Ginecologico", 17, "¿Semanas de embarazo?", "Numero" },
                    { 18, true, "Quirurgico", 18, "¿Ha tenido cirugías anteriores? Especifique.", "Texto" },
                    { 19, true, "Medicamentos", 19, "¿Toma algún medicamento actualmente? Especifique.", "Texto" },
                    { 20, true, "Hematologico", 20, "¿Ha presentado sangrado excesivo en procedimientos previos?", "SiNo" }
                });

            migrationBuilder.InsertData(
                table: "EstadosCita",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Programada" },
                    { 2, "Confirmada" },
                    { 3, "Atendida" },
                    { 4, "Cancelada" },
                    { 5, "NoAsistio" }
                });

            migrationBuilder.InsertData(
                table: "EstadosDentales",
                columns: new[] { "Id", "Activo", "Color", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "#FFFFFF", "Sano" },
                    { 2, true, "#E53935", "Caries" },
                    { 3, true, "#1E88E5", "Restaurado" },
                    { 4, true, "#9E9E9E", "Ausente" },
                    { 5, true, "#FB8C00", "ExtraccionIndicada" },
                    { 6, true, "#8E24AA", "Protesis" },
                    { 7, true, "#FDD835", "Corona" },
                    { 8, true, "#43A047", "TratamientoPendiente" }
                });

            migrationBuilder.InsertData(
                table: "EstadosTratamiento",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "EnProceso" },
                    { 3, "Completado" },
                    { 4, "Cancelado" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Acceso total al sistema", "Administrador" },
                    { 2, "Acceso clínico", "Odontologo" },
                    { 3, "Acceso administrativo", "Asistente" }
                });

            migrationBuilder.InsertData(
                table: "TiposTratamiento",
                columns: new[] { "Id", "Activo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Limpieza" },
                    { 2, true, "Endodoncia" },
                    { 3, true, "Extraccion" },
                    { 4, true, "Resina" },
                    { 5, true, "Corona" },
                    { 6, true, "Blanqueamiento" },
                    { 7, true, "Ortodoncia" },
                    { 8, true, "Implante" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_ConsultaId",
                table: "Archivos",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_PacienteId",
                table: "Archivos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_UsuarioSubidaId",
                table: "Archivos",
                column: "UsuarioSubidaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EstadoCitaId",
                table: "Citas",
                column: "EstadoCitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_FechaHoraInicio",
                table: "Citas",
                column: "FechaHoraInicio");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_OdontologoId",
                table: "Citas",
                column: "OdontologoId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_PacienteId",
                table: "Citas",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_CitaId",
                table: "Consultas",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_Fecha",
                table: "Consultas",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_OdontologoId",
                table: "Consultas",
                column: "OdontologoId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_PacienteId",
                table: "Consultas",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriaMedicaRespuestas_HistoriaMedicaId_PreguntaId",
                table: "HistoriaMedicaRespuestas",
                columns: new[] { "HistoriaMedicaId", "PreguntaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistoriaMedicaRespuestas_PreguntaId",
                table: "HistoriaMedicaRespuestas",
                column: "PreguntaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriasMedicas_PacienteId",
                table: "HistoriasMedicas",
                column: "PacienteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OdontogramaDetalles_EstadoDentalId",
                table: "OdontogramaDetalles",
                column: "EstadoDentalId");

            migrationBuilder.CreateIndex(
                name: "IX_OdontogramaDetalles_OdontogramaId_NumeroDiente",
                table: "OdontogramaDetalles",
                columns: new[] { "OdontogramaId", "NumeroDiente" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odontogramas_Fecha",
                table: "Odontogramas",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_Odontogramas_OdontologoId",
                table: "Odontogramas",
                column: "OdontologoId");

            migrationBuilder.CreateIndex(
                name: "IX_Odontogramas_PacienteActual",
                table: "Odontogramas",
                column: "PacienteId",
                unique: true,
                filter: "[EsActual] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_Documento",
                table: "Pacientes",
                column: "Documento",
                unique: true,
                filter: "[Documento] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Nombre",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_ConsultaId",
                table: "Tratamientos",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_EstadoTratamientoId",
                table: "Tratamientos",
                column: "EstadoTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_PacienteId",
                table: "Tratamientos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_TipoTratamientoId",
                table: "Tratamientos",
                column: "TipoTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NombreUsuario",
                table: "Usuarios",
                column: "NombreUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId",
                table: "Usuarios",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archivos");

            migrationBuilder.DropTable(
                name: "HistoriaMedicaRespuestas");

            migrationBuilder.DropTable(
                name: "OdontogramaDetalles");

            migrationBuilder.DropTable(
                name: "Tratamientos");

            migrationBuilder.DropTable(
                name: "CatalogoPreguntasMedicas");

            migrationBuilder.DropTable(
                name: "HistoriasMedicas");

            migrationBuilder.DropTable(
                name: "EstadosDentales");

            migrationBuilder.DropTable(
                name: "Odontogramas");

            migrationBuilder.DropTable(
                name: "Consultas");

            migrationBuilder.DropTable(
                name: "EstadosTratamiento");

            migrationBuilder.DropTable(
                name: "TiposTratamiento");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "EstadosCita");

            migrationBuilder.DropTable(
                name: "Pacientes");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
