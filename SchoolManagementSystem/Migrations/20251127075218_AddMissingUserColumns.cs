using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingUserColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add Address column if it doesn't exist
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS AspNetUsers_temp AS SELECT * FROM AspNetUsers;
                DROP TABLE AspNetUsers;
                CREATE TABLE AspNetUsers (
                    Id TEXT NOT NULL PRIMARY KEY,
                    UserName TEXT,
                    NormalizedUserName TEXT,
                    Email TEXT,
                    NormalizedEmail TEXT,
                    EmailConfirmed INTEGER NOT NULL,
                    PasswordHash TEXT,
                    SecurityStamp TEXT,
                    ConcurrencyStamp TEXT,
                    PhoneNumber TEXT,
                    PhoneNumberConfirmed INTEGER NOT NULL,
                    TwoFactorEnabled INTEGER NOT NULL,
                    LockoutEnd TEXT,
                    LockoutEnabled INTEGER NOT NULL,
                    AccessFailedCount INTEGER NOT NULL,
                    FirstName TEXT NOT NULL DEFAULT '',
                    LastName TEXT NOT NULL DEFAULT '',
                    ProfilePhoto TEXT,
                    Address TEXT,
                    CreatedAt TEXT NOT NULL
                );
                INSERT INTO AspNetUsers SELECT 
                    Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
                    TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount,
                    FirstName, LastName, ProfilePhoto, NULL as Address, CreatedAt
                FROM AspNetUsers_temp;
                DROP TABLE AspNetUsers_temp;
            ");

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7480));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7490));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7500));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7500));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7510));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7520));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7520));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7530));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7550));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7570));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7570));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7580));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7580));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7610));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7660));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7660));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7670));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7670));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7680));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7690));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(7800));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(8090));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(8090));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(8090));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(8100));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 52, 16, 307, DateTimeKind.Utc).AddTicks(8100));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7000));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7080));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7080));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7110));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7150));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7160));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7170));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7170));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "TransportBuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 7, 33, 16, 914, DateTimeKind.Utc).AddTicks(7450));
        }
    }
}
