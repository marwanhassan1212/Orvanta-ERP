using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orvanta.Migrations
{
    /// <inheritdoc />
    public partial class addedInventoryAdjustmentApprovalHistories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryAdjustmentApprovalHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryAdjustmentId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PerformedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PerformedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryAdjustmentApprovalHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryAdjustmentApprovalHistories_AspNetUsers_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryAdjustmentApprovalHistories_InventoryAdjustments_InventoryAdjustmentId",
                        column: x => x.InventoryAdjustmentId,
                        principalTable: "InventoryAdjustments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryAdjustmentApprovalHistories_InventoryAdjustmentId_PerformedAt",
                table: "InventoryAdjustmentApprovalHistories",
                columns: new[] { "InventoryAdjustmentId", "PerformedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryAdjustmentApprovalHistories_PerformedByUserId",
                table: "InventoryAdjustmentApprovalHistories",
                column: "PerformedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryAdjustmentApprovalHistories");
        }
    }
}
