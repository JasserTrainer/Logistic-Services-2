using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistic_Services.Migrations
{
    public partial class tempos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1027));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1028));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1046));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1048));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1035));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(1037));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(929));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 5, 29, 19, 20, 56, 642, DateTimeKind.Utc).AddTicks(931));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5192));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5237));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5239));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5215));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(5217));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(4882));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 11, 21, 6, 32, 324, DateTimeKind.Utc).AddTicks(4888));
        }
    }
}
