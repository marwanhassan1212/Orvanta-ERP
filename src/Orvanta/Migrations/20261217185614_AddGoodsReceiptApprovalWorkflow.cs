using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orvanta.Migrations
{
    /// <inheritdoc />
    public partial class AddGoodsReceiptApprovalWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "GoodsReceipts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUserId",
                table: "GoodsReceipts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "GoodsReceipts",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "GoodsReceipts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_ApprovedByUserId",
                table: "GoodsReceipts",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_Status",
                table: "GoodsReceipts",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceipts_AspNetUsers_ApprovedByUserId",
                table: "GoodsReceipts",
                column: "ApprovedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceipts_AspNetUsers_ApprovedByUserId",
                table: "GoodsReceipts");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipts_ApprovedByUserId",
                table: "GoodsReceipts");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipts_Status",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "GoodsReceipts");
        }
    }
}
