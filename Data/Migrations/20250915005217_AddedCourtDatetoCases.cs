using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PoliceSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedCourtDatetoCases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CourtDate",
                table: "Cases",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CourtDate",
                table: "Cases");
        }
    }
}
