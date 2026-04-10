using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class updaterefreshtoken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "f3753f9f-b3ff-4bb8-8b16-91f34088444a", new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4408) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "098eb1e8-2855-4fcc-8660-29f53230f538", new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4416) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "6c11e774-cf3c-4fbe-8916-6a2e8a8c1c00", new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4419) });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 5, 4, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 5, 5, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4680));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4715));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4717));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4598));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4600));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4602));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 16, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4628), new DateTime(2025, 4, 26, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4622) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 5, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4630), new DateTime(2025, 5, 1, 8, 7, 26, 599, DateTimeKind.Utc).AddTicks(4629) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "0e19204b-ceb1-466a-83f9-ec458dda7d9e", new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1391) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "0cb3c84a-af40-4e96-9986-d7126f2f7cc3", new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1431) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "4230bc40-c85c-4e26-af9e-6cc34e7f3fad", new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1449) });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 5, 4, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1693));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 5, 5, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1696));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1732));

            migrationBuilder.UpdateData(
                table: "ProductReviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1733));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1615));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1617));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 6, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1619));

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 5, 16, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1643), new DateTime(2025, 4, 26, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1637) });

            migrationBuilder.UpdateData(
                table: "Promotions",
                keyColumn: "PromoID",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 6, 5, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1645), new DateTime(2025, 5, 1, 7, 54, 42, 528, DateTimeKind.Utc).AddTicks(1644) });
        }
    }
}
