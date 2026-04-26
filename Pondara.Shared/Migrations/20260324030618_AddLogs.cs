using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pondara.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "WeightLogs",
                newName: "WeighedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeighedAt",
                table: "WeightLogs",
                newName: "Date");
        }
    }
}
