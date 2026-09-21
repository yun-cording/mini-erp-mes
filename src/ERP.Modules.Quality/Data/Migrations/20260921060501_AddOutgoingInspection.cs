using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Modules.Quality.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOutgoingInspection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OutgoingInspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    ShipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShipmentLineId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_OutgoingInspections", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OutgoingInspections_Code",
                table: "OutgoingInspections",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutgoingInspections_ShipmentLineId",
                table: "OutgoingInspections",
                column: "ShipmentLineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OutgoingInspections");
        }
    }
}
