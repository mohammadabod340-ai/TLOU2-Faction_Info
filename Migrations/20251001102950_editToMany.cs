using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GunsStore.Migrations
{
    /// <inheritdoc />
    public partial class editToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Guns_FactionId",
                table: "Guns");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Guns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Guns_FactionId",
                table: "Guns",
                column: "FactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Guns_FactionId",
                table: "Guns");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Guns",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Guns_FactionId",
                table: "Guns",
                column: "FactionId",
                unique: true);
        }
    }
}
