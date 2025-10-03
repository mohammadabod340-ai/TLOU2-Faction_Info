using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GunsStore.Migrations
{
    /// <inheritdoc />
    public partial class t4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Factions",
                columns: new[] { "Id", "Description", "ImagePath", "Name" },
                values: new object[] { 1, "minace", "Here it is ", "Scars" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
