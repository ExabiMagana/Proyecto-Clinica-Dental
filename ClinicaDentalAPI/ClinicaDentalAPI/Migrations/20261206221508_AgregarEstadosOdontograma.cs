using ClinicaDentalAPI.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaDentalAPI.Migrations
{
    [DbContext(typeof(ClinicaDentalDbContext))]
    [Migration("20261206221508_AgregarEstadosOdontograma")]
    public partial class AgregarEstadosOdontograma : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EstadosDentales",
                columns: new[] { "Id", "Nombre", "Color", "Activo" },
                columnTypes: new[] { "int", "nvarchar(50)", "nvarchar(10)", "bit" },
                values: new object[,]
                {
                    { 9, "EndodonciaIndicada", "#E53935", true },
                    { 10, "EndodonciaRealizada", "#1E88E5", true },
                    { 11, "CoronaIndicada", "#E53935", true },
                    { 12, "CoronaRealizada", "#1E88E5", true },
                    { 13, "Absceso", "#E53935", true },
                    { 14, "ProtesisFijaIndicada", "#E53935", true },
                    { 15, "ProtesisFijaRealizada", "#1E88E5", true },
                    { 16, "ProtesisRemovibleIndicada", "#E53935", true },
                    { 17, "ProtesisRemovibleRealizada", "#1E88E5", true },
                    { 18, "PadecimientoPersonalizado", "#8E24AA", true }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "EstadosDentales", keyColumn: "Id", keyColumnType: "int",
                keyValues: new object[] { 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 });
        }
    }
}
