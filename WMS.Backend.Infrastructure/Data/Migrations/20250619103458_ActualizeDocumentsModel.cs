using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WMS.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizeDocumentsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "OrderOutProducts",
                newName: "PlannedQuantity");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "OrderInProducts",
                newName: "PlannedQuantity");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "OrdersOut",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "OrdersIn",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "ActualQuantity",
                table: "OrderOutProducts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ActualQuantity",
                table: "OrderInProducts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrdersOut");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrdersIn");

            migrationBuilder.DropColumn(
                name: "ActualQuantity",
                table: "OrderOutProducts");

            migrationBuilder.DropColumn(
                name: "ActualQuantity",
                table: "OrderInProducts");

            migrationBuilder.RenameColumn(
                name: "PlannedQuantity",
                table: "OrderOutProducts",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "PlannedQuantity",
                table: "OrderInProducts",
                newName: "Quantity");
        }
    }
}
