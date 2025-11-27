using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldLowerLimitAndUpperLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceValue",
                schema: "public",
                table: "FlaggingRules");

            migrationBuilder.AddColumn<double>(
                name: "LowerLimit",
                schema: "public",
                table: "FlaggingRules",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "UpperLimit",
                schema: "public",
                table: "FlaggingRules",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LowerLimit",
                schema: "public",
                table: "FlaggingRules");

            migrationBuilder.DropColumn(
                name: "UpperLimit",
                schema: "public",
                table: "FlaggingRules");

            migrationBuilder.AddColumn<double>(
                name: "ReferenceValue",
                schema: "public",
                table: "FlaggingRules",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
