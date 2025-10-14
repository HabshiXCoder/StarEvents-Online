using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Starevents.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePromoCodeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpiryDate",
                table: "PromoCodes",
                newName: "Expiry");

            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                table: "PromoCodes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "EventId",
                table: "PromoCodes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "PromoCodes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_EventId",
                table: "PromoCodes",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromoCodes_Events_EventId",
                table: "PromoCodes",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromoCodes_Events_EventId",
                table: "PromoCodes");

            migrationBuilder.DropIndex(
                name: "IX_PromoCodes_EventId",
                table: "PromoCodes");

            migrationBuilder.DropColumn(
                name: "Discount",
                table: "PromoCodes");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "PromoCodes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "PromoCodes");

            migrationBuilder.RenameColumn(
                name: "Expiry",
                table: "PromoCodes",
                newName: "ExpiryDate");
        }
    }
}
