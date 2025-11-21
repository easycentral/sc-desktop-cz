using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityCentral.Data.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioControl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScenarioControls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RiskScenarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    ControlId = table.Column<int>(type: "INTEGER", nullable: false),
                    Note = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScenarioControls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScenarioControls_Controls_ControlId",
                        column: x => x.ControlId,
                        principalTable: "Controls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScenarioControls_RiskScenarios_RiskScenarioId",
                        column: x => x.RiskScenarioId,
                        principalTable: "RiskScenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScenarioControls_ControlId",
                table: "ScenarioControls",
                column: "ControlId");

            migrationBuilder.CreateIndex(
                name: "IX_ScenarioControls_RiskScenarioId",
                table: "ScenarioControls",
                column: "RiskScenarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScenarioControls");
        }
    }
}
