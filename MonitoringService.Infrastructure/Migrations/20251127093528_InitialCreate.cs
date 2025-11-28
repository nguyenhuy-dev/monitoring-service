using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MonitoringService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "FlaggingDefinitions",
                schema: "public",
                columns: table => new
                {
                    FlaggingDefinitionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FlagCode = table.Column<string>(type: "text", nullable: false),
                    FlagDescription = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlaggingDefinitions", x => x.FlaggingDefinitionId);
                });

            migrationBuilder.CreateTable(
                name: "TestDefinitions",
                schema: "public",
                columns: table => new
                {
                    TestDefinitionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestName = table.Column<string>(type: "text", nullable: false),
                    TestCode = table.Column<string>(type: "text", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    Gender = table.Column<bool>(type: "boolean", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TestDefinitionDescription = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestDefinitions", x => x.TestDefinitionId);
                });

            migrationBuilder.CreateTable(
                name: "TestResultRaws",
                schema: "public",
                columns: table => new
                {
                    TestResultRawId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestResultId = table.Column<Guid>(type: "uuid", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestResultRaws", x => x.TestResultRawId);
                });

            migrationBuilder.CreateTable(
                name: "FlaggingRules",
                schema: "public",
                columns: table => new
                {
                    FlaggingRuleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestDefinitionId = table.Column<int>(type: "integer", nullable: false),
                    FlaggingDefinitionId = table.Column<int>(type: "integer", nullable: false),
                    LowerLimit = table.Column<double>(type: "double precision", nullable: true),
                    UpperLimit = table.Column<double>(type: "double precision", nullable: true),
                    Tolerance = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlaggingRules", x => x.FlaggingRuleId);
                    table.ForeignKey(
                        name: "FK_FlaggingRules_FlaggingDefinitions_FlaggingDefinitionId",
                        column: x => x.FlaggingDefinitionId,
                        principalSchema: "public",
                        principalTable: "FlaggingDefinitions",
                        principalColumn: "FlaggingDefinitionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FlaggingRules_TestDefinitions_TestDefinitionId",
                        column: x => x.TestDefinitionId,
                        principalSchema: "public",
                        principalTable: "TestDefinitions",
                        principalColumn: "TestDefinitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FlaggingRules_FlaggingDefinitionId",
                schema: "public",
                table: "FlaggingRules",
                column: "FlaggingDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FlaggingRules_TestDefinitionId",
                schema: "public",
                table: "FlaggingRules",
                column: "TestDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestDefinitions_TestCode",
                schema: "public",
                table: "TestDefinitions",
                column: "TestCode");

            migrationBuilder.CreateIndex(
                name: "IX_TestResultRaws_TestResultId_CreatedBy",
                schema: "public",
                table: "TestResultRaws",
                columns: new[] { "TestResultId", "CreatedBy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlaggingRules",
                schema: "public");

            migrationBuilder.DropTable(
                name: "TestResultRaws",
                schema: "public");

            migrationBuilder.DropTable(
                name: "FlaggingDefinitions",
                schema: "public");

            migrationBuilder.DropTable(
                name: "TestDefinitions",
                schema: "public");
        }
    }
}
