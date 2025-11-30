using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddTransportAndSportsFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RouteName",
                table: "TransportBuses",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Stops",
                table: "TransportBuses",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleRegistration",
                table: "TransportBuses",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GradeLevel",
                table: "SportsTeams",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(6980));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(6990));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7000), "Grade 1 - Section C", 1, "Grade 1C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7010), "Grade 2 - Section A", "Grade 2A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7010), "Grade 2 - Section B", 2, "Grade 2B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7020), "Grade 2 - Section C", 2, "Grade 2C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7030), "Grade 3 - Section A", 3, "Grade 3A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7030), "Grade 3 - Section B", 3, "Grade 3B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7050), "Grade 3 - Section C", 3, "Grade 3C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7070), "Grade 4 - Section A", 4, "Grade 4A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7070), "Grade 4 - Section B", 4, "Grade 4B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7080), "Grade 4 - Section C", 4, "Grade 4C" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7080), "Grade 5 - Section A", 5, "Grade 5A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7110), "Grade 5 - Section B", 5, "Grade 5B" });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "AcademicYear", "CreatedAt", "Description", "Grade", "Name" },
                values: new object[,]
                {
                    { 15, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7150), "Grade 5 - Section C", 5, "Grade 5C" },
                    { 16, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7160), "Grade 6 - Section A", 6, "Grade 6A" },
                    { 17, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7170), "Grade 6 - Section B", 6, "Grade 6B" },
                    { 18, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7170), "Grade 6 - Section C", 6, "Grade 6C" },
                    { 19, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7180), "Grade 7 - Section A", 7, "Grade 7A" },
                    { 20, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7180), "Grade 7 - Section B", 7, "Grade 7B" },
                    { 21, 2025, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7190), "Grade 7 - Section C", 7, "Grade 7C" }
                });

            migrationBuilder.InsertData(
                table: "TransportBuses",
                columns: new[] { "Id", "BusName", "BusNumber", "Capacity", "CreatedAt", "DriverName", "DriverPhone", "IsActive", "RouteName", "Stops", "VehicleRegistration" },
                values: new object[,]
                {
                    { 1, "North Ridge Pickup Route", "BUS001", 45, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7360), "John Mkhize", "0821234567", true, "North Ridge Pickup Route", "North Ridge Primary, Oak Street, Pine Avenue, Main Road", "GP 123-456" },
                    { 2, "WestLeaf Drop-Off Route", "BUS002", 50, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7370), "Sarah Ndlovu", "0822345678", true, "WestLeaf Drop-Off Route", "WestLeaf Mall, Elm Street, Maple Drive, School Gate", "GP 234-567" },
                    { 3, "Sports Day Shuttle – East", "BUS003", 40, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7370), "David Botha", "0823456789", true, "Sports Day Shuttle – East", "East Campus, Sports Complex, Main Field", "GP 345-678" },
                    { 4, "Sports Day Shuttle – West", "BUS004", 40, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7380), "Thabo Molefe", "0824567890", true, "Sports Day Shuttle – West", "West Campus, Stadium Entrance, Parking Lot", "GP 456-789" },
                    { 5, "Central City Morning + Afternoon", "BUS005", 55, new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7450), "Maria van der Merwe", "0825678901", true, "Central City Morning + Afternoon", "City Center, Railway Station, Bus Terminal, School", "GP 567-890" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DeleteData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "RouteName",
                table: "TransportBuses");

            migrationBuilder.DropColumn(
                name: "Stops",
                table: "TransportBuses");

            migrationBuilder.DropColumn(
                name: "VehicleRegistration",
                table: "TransportBuses");

            migrationBuilder.DropColumn(
                name: "GradeLevel",
                table: "SportsTeams");

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(310));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(320));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(330), "Grade 2 - Section A", 2, "Grade 2A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(340), "Grade 2 - Section B", "Grade 2B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(340), "Grade 3 - Section A", 3, "Grade 3A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(350), "Grade 3 - Section B", 3, "Grade 3B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(360), "Grade 4 - Section A", 4, "Grade 4A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(360), "Grade 4 - Section B", 4, "Grade 4B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(380), "Grade 5 - Section A", 5, "Grade 5A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(400), "Grade 5 - Section B", 5, "Grade 5B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(410), "Grade 6 - Section A", 6, "Grade 6A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(410), "Grade 6 - Section B", 6, "Grade 6B" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(420), "Grade 7 - Section A", 7, "Grade 7A" });

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "Description", "Grade", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 7, 28, 29, 35, DateTimeKind.Utc).AddTicks(440), "Grade 7 - Section B", 7, "Grade 7B" });
        }
    }
}
