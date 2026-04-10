using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "Status" },
                values: new object[] { "8664bee4-04aa-4ae1-a5e8-1991f8a25c0b", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7401), true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "Status" },
                values: new object[] { "f315f974-23ea-4810-aa2d-6c9ddc282ccf", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7417), true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "Status" },
                values: new object[] { "2043d2d4-caa7-4a0d-87d0-acf7a1fde69c", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7420), true });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 5, 5, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7702));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 5, 6, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7705));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7771));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7772));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7620));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7622));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7623));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 17, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7653), new DateTime(2025, 4, 27, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7643) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 6, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7655), new DateTime(2025, 5, 2, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7654) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "83f45109-aba9-499a-822d-b1ad905b7414", new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8756) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "ec19b88d-1fd9-4382-ac09-81f6e5d5cf5c", new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8760) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "832e7a09-765f-4e68-9b24-bdce12ecab13", new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8763) });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 5, 4, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(9017));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 5, 5, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(9019));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(9062));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(9064));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8934));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8936));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8938));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 16, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8962), new DateTime(2025, 4, 26, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8956) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 5, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8964), new DateTime(2025, 5, 1, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8964) });
        }
    }
}
