using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiPresupuestos.Database.Migrations
{
    /// <inheritdoc />
    public partial class AgregarFechaNacimientoUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaNacimiento",
                table: "AspNetUsers",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaNacimiento",
                table: "AspNetUsers");
        }
    }
}
