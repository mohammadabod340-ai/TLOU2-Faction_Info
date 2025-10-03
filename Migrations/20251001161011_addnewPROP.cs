using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GunsStore.Migrations
{
    /// <inheritdoc />
    public partial class addnewPROP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "famousSentence",
                table: "Factions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 1,
                column: "famousSentence",
                value: "FEAL HER LOVE");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 2,
                column: "famousSentence",
                value: "ONE GOT OUT");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 3,
                column: "famousSentence",
                value: "LET YOUR DEATH BE SWIFT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "famousSentence",
                table: "Factions");
        }
    }
}
