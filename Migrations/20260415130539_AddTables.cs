using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BajajElectricals.Migrations
{
    /// <inheritdoc />
    public partial class AddTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Retailers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RetailerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pincode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IndustryCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmittedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Retailers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RetailerEvaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RetailerId = table.Column<int>(type: "int", nullable: false),
                    PrimaryOrientation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryOrientation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoreFormat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayStructure = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellingBehavior = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoreSizeBand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BrandPresence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryDepth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CatchmentPower = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FmrData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinalEnvironmentCluster = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BajajPotential = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BajajPotentialTier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FmrScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FmrBand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpportunityType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetailerEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RetailerEvaluations_Retailers_RetailerId",
                        column: x => x.RetailerId,
                        principalTable: "Retailers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RetailerEvaluations_RetailerId",
                table: "RetailerEvaluations",
                column: "RetailerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RetailerEvaluations");

            migrationBuilder.DropTable(
                name: "Retailers");
        }
    }
}
