using ClinicaDentalAPI.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaDentalAPI.Migrations
{
    [DbContext(typeof(ClinicaDentalDbContext))]
    [Migration("20261206223745_CambiarColorPadecimientoPersonalizado")]
    public partial class CambiarColorPadecimientoPersonalizado : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [EstadosDentales] SET [Color] = N'#F9A825' WHERE [Id] = 18;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [EstadosDentales] SET [Color] = N'#8E24AA' WHERE [Id] = 18;");
        }
    }
}
