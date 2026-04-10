using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Products",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JwtId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateExpire = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                columns: new[] { "CreatedAt", "Image" },
                values: new object[] { new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8934), "https://example.com/images/smartphone.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Image" },
                values: new object[] { new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8936), "https://example.com/images/laptop.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Image" },
                values: new object[] { new DateTime(2025, 5, 6, 8, 23, 0, 914, DateTimeKind.Utc).AddTicks(8938), "https://example.com/images/book.jpg" });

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

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "Products");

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
    }
}
