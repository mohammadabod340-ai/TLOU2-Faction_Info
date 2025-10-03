using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GunsStore.Migrations
{
    /// <inheritdoc />
    public partial class addBios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "A religiously fanatic group living in the wilderness, recognizable by their masks and ritualistic markings. They are highly organized, secretive, and deadly, using stealth, bows, and traps to ambush enemies. They follow strict rules and punish those who disobey, making them a dangerous and unpredictable faction in the game.");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "A brutal, sadistic group in the Salt Lake City area. They survive by raiding, enslaving, and terrorizing others. They are known for using fear and violence to maintain control and are considered one of the most dangerous groups in the game.");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "A militant group based in Seattle. They are organized, trained, and often aggressive, fighting for control of territory and resources after the outbreak. Their members are tough and loyal to the group, but they can be ruthless to outsiders.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "minace");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Rat");

            migrationBuilder.UpdateData(
                table: "Factions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Soldier");
        }
    }
}
