using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityCentral.Data.Migrations
{
    /// <inheritdoc />
    public partial class RiskScenario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RiskScenarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ProbabilityId = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskLevel = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskLevelMethod = table.Column<int>(type: "INTEGER", nullable: false),
                    ConfImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    IntegImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    AvailImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    FinImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    ReputImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    OverallImpactVal = table.Column<int>(type: "INTEGER", nullable: false),
                    ConfImpact = table.Column<string>(type: "TEXT", nullable: false),
                    IntegImpact = table.Column<string>(type: "TEXT", nullable: false),
                    AvailImpact = table.Column<string>(type: "TEXT", nullable: false),
                    FinImpact = table.Column<string>(type: "TEXT", nullable: false),
                    ReputImpact = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskScenarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskScenarios_Probabilities_ProbabilityId",
                        column: x => x.ProbabilityId,
                        principalTable: "Probabilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskScenarios_ProbabilityId",
                table: "RiskScenarios",
                column: "ProbabilityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskScenarios");
        }
    }
}
