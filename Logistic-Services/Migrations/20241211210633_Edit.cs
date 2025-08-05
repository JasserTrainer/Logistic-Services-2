using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistic_Services.Migrations
{
    public partial class Edit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ServiceName",
                table: "Users",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Units",
                table: "OrderServiceEmployees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCheckedOut",
                table: "Orders",
                type: "tinyint(1)",
                nullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Units",
                table: "OrderServiceEmployees");

            migrationBuilder.DropColumn(
                name: "IsCheckedOut",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6132));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6134));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6161));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6162));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6145));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6147));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6022));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 7, 17, 14, 26, 418, DateTimeKind.Utc).AddTicks(6025));
        }
    }
}
