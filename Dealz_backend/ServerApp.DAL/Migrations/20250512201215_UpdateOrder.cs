using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Orders",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Postcode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "eb00b725-8f61-4a4d-9387-47571c0cb769", new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(8454) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "20d4ba07-c24b-4e0a-a1c4-3bc04db3b1e4", new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(8459) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "8d325c29-4635-4d94-84cf-367014c519ec", new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(8462) });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                columns: new[] { "Address", "FirstName", "IsPaid", "LastName", "OrderDate", "PaidAt", "Phone", "Postcode" },
                values: new object[] { null, null, null, null, new DateTime(2025, 5, 10, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9277), null, null, null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                columns: new[] { "Address", "FirstName", "IsPaid", "LastName", "OrderDate", "PaidAt", "Phone", "Postcode" },
                values: new object[] { null, null, null, null, new DateTime(2025, 5, 11, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9282), null, null, null });

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 11, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9445));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 11, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9447));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9114));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9116));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9120));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 22, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9170), new DateTime(2025, 5, 2, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9163) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 11, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9173), new DateTime(2025, 5, 7, 20, 12, 14, 117, DateTimeKind.Utc).AddTicks(9173) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Postcode",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "36869e09-0032-486b-a806-0fec577036ce", new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(231) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "7f406e86-c703-48d0-9cb7-99cb8d477d49", new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(240) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "7d4cc005-c164-4637-a10f-4dc9a8ea7ca2", new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(258) });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 5, 10, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(718));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 5, 11, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(722));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 11, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(854));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 11, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(855));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(615));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(617));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 12, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(619));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 22, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(652), new DateTime(2025, 5, 2, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 11, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(655), new DateTime(2025, 5, 7, 18, 30, 25, 998, DateTimeKind.Utc).AddTicks(655) });
        }
    }
}
