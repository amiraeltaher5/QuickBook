using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuickBookPro.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "AppointmentDate", "CreatedAt", "CustomerName", "IsDeleted", "Phone", "ServiceName", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Ziad Rafat", false, "01012345678", "Haircut", null },
                    { 2, new DateTime(2026, 4, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Amira Mohammed", false, "01098765432", "Massage", null },
                    { 3, new DateTime(2026, 4, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Saher Abdou", false, "01156789012", "Facial", null },
                    { 4, new DateTime(2026, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Layla Hassan", false, "01234567890", "Manicure", null },
                    { 5, new DateTime(2026, 4, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Omar Sherif", false, "01187654321", "Hair Coloring", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");
        }
    }
}
