using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Modules.Quality.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessInspection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InboundInspectionId",
                table: "NonconformanceReports",
                newName: "SourceInspectionId");

            migrationBuilder.AddColumn<int>(
                name: "SourceType",
                table: "NonconformanceReports",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ProcessInspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    WorkOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductionResultId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_ProcessInspections", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessInspections_Code",
                table: "ProcessInspections",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessInspections_ProductionResultId",
                table: "ProcessInspections",
                column: "ProductionResultId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcessInspections");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "NonconformanceReports");

            migrationBuilder.RenameColumn(
                name: "SourceInspectionId",
                table: "NonconformanceReports",
                newName: "InboundInspectionId");
        }
    }
}
