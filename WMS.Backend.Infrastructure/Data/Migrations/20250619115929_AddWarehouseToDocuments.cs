using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WMS.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseToDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "OrdersOut",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "OrdersIn",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_OrdersOut_WarehouseId",
                table: "OrdersOut",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdersIn_WarehouseId",
                table: "OrdersIn",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersIn_Warehouses_WarehouseId",
                table: "OrdersIn",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersOut_Warehouses_WarehouseId",
                table: "OrdersOut",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdersIn_Warehouses_WarehouseId",
                table: "OrdersIn");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersOut_Warehouses_WarehouseId",
                table: "OrdersOut");

            migrationBuilder.DropIndex(
                name: "IX_OrdersOut_WarehouseId",
                table: "OrdersOut");

            migrationBuilder.DropIndex(
                name: "IX_OrdersIn_WarehouseId",
                table: "OrdersIn");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "OrdersOut");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "OrdersIn");
        }
    }
}
