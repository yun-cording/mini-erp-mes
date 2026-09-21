using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Modules.Quality.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InboundInspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    GoodsReceiptId = table.Column<Guid>(type: "uuid", nullable: false),
                    GoodsReceiptLineId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionStandardId = table.Column<Guid>(type: "uuid", nullable: true),
                    InspectionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    InspectorName = table.Column<string>(type: "text", nullable: false),
                    InspectedQuantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    PassedQuantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    FailedQuantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Result = table.Column<int>(type: "integer", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundInspections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NonconformanceReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    InboundInspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ReportedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ResolutionNote = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonconformanceReports", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InboundInspections_Code",
                table: "InboundInspections",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InboundInspections_GoodsReceiptLineId",
                table: "InboundInspections",
                column: "GoodsReceiptLineId");

            migrationBuilder.CreateIndex(
                name: "IX_NonconformanceReports_Code",
                table: "NonconformanceReports",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InboundInspections");

            migrationBuilder.DropTable(
                name: "NonconformanceReports");
        }
    }
}
