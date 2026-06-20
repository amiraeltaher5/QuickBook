using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickBookPro.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Price", "ServiceName" },
                values: new object[] { 150m, "Code Review Session" });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Price", "ServiceName" },
                values: new object[] { 300m, "Technical Consultation" });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Price", "ServiceName" },
                values: new object[] { 200m, "UI/UX Design Session" });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CustomerName", "Price", "ServiceName" },
                values: new object[] { "Mostafa Rasheedy", 100m, "Database Optimization" });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CustomerName", "Price", "ServiceName" },
                values: new object[] { "Aya Abdelkhalk", 250m, "API Integration" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                column: "ServiceName",
                value: "Haircut");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                column: "ServiceName",
                value: "Massage");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                column: "ServiceName",
                value: "Facial");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CustomerName", "ServiceName" },
                values: new object[] { "Layla Hassan", "Manicure" });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CustomerName", "ServiceName" },
                values: new object[] { "Omar Sherif", "Hair Coloring" });
        }
    }
}
