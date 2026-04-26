using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pondara.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSettingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WeightGoal = table.Column<double>(type: "REAL", nullable: false),
                    CalorieGoal = table.Column<double>(type: "REAL", nullable: false),
                    FiberGoal = table.Column<double>(type: "REAL", nullable: false),
                    ProteinGoal = table.Column<double>(type: "REAL", nullable: false),
                    Dose = table.Column<double>(type: "REAL", nullable: false),
                    MedicationType = table.Column<int>(type: "INTEGER", nullable: false),
                    MedicationFrequency = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Settings");
        }
    }
}
