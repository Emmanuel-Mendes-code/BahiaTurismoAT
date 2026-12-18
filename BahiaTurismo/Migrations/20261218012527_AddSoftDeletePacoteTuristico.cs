using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BahiaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeletePacoteTuristico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "PacotesTuristicos",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "PacotesTuristicos");
        }
    }
}
