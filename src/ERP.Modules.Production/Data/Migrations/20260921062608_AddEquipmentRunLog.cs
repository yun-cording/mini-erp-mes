using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Modules.Production.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentRunLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquipmentRunLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    LogDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PlannedMinutes = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    DowntimeMinutes = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ProducedQuantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    GoodQuantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentRunLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentRunLogs_Code",
                table: "EquipmentRunLogs",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentRunLogs_EquipmentId",
                table: "EquipmentRunLogs",
                column: "EquipmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquipmentRunLogs");
        }
    }
}
