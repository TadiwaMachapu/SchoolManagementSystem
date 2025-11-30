using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedForDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3200), "Grade 1 Class", "Grade 1" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3210), "Grade 2 Class", 2, "Grade 2" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3210), "Grade 3 Class", 3, "Grade 3" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3220), "Grade 4 Class", 4, "Grade 4" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3230), "Grade 5 Class", 5, "Grade 5" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3240), "Grade 6 Class", 6, "Grade 6" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3240), "Grade 7 Class", 7, "Grade 7" });

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3410));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3410));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3420));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 8, 24, 9, 394, DateTimeKind.Utc).AddTicks(3420));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9700), "Grade 1 - Section A", "Grade 1A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9710), "Grade 1 - Section B", 1, "Grade 1B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9720), "Grade 1 - Section C", 1, "Grade 1C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9730), "Grade 2 - Section A", 2, "Grade 2A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9740), "Grade 2 - Section B", 2, "Grade 2B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9750), "Grade 2 - Section C", 2, "Grade 2C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9750), "Grade 3 - Section A", 3, "Grade 3A" });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "AcademicYear", "CreatedAt", "Description", "Grade", "Name" },
                values: new object[,]
                {
                    { 8, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9760), "Grade 3 - Section B", 3, "Grade 3B" },
                    { 9, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9770), "Grade 3 - Section C", 3, "Grade 3C" },
                    { 10, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9790), "Grade 4 - Section A", 4, "Grade 4A" },
                    { 11, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9800), "Grade 4 - Section B", 4, "Grade 4B" },
                    { 12, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9810), "Grade 4 - Section C", 4, "Grade 4C" },
                    { 13, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9810), "Grade 5 - Section A", 5, "Grade 5A" },
                    { 14, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9840), "Grade 5 - Section B", 5, "Grade 5B" },
                    { 15, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9880), "Grade 5 - Section C", 5, "Grade 5C" },
                    { 16, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9890), "Grade 6 - Section A", 6, "Grade 6A" },
                    { 17, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9900), "Grade 6 - Section B", 6, "Grade 6B" },
                    { 18, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9900), "Grade 6 - Section C", 6, "Grade 6C" },
                    { 19, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9910), "Grade 7 - Section A", 7, "Grade 7A" },
                    { 20, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9920), "Grade 7 - Section B", 7, "Grade 7B" },
                    { 21, 2025, new DateTime(2025, 11, 27, 7, 55, 18, 500, DateTimeKind.Utc).AddTicks(9920), "Grade 7 - Section C", 7, "Grade 7C" }
                });

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 55, 18, 501, DateTimeKind.Utc).AddTicks(110));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 55, 18, 501, DateTimeKind.Utc).AddTicks(120));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 55, 18, 501, DateTimeKind.Utc).AddTicks(120));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 55, 18, 501, DateTimeKind.Utc).AddTicks(120));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 55, 18, 501, DateTimeKind.Utc).AddTicks(130));
        }
    }
}
