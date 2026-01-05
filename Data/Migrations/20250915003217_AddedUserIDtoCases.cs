using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PoliceSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedUserIDtoCases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FiledById",
                table: "Cases",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cases_FiledById",
                table: "Cases",
                column: "FiledById");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_AspNetUsers_FiledById",
                table: "Cases",
                column: "FiledById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_AspNetUsers_FiledById",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_FiledById",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "FiledById",
                table: "Cases");
        }
    }
}
