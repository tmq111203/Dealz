using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SellerBankInfos",
                columns: table => new
                {
                    SellerBankId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellerId = table.Column<int>(type: "int", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountHolder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerBankInfos", x => x.SellerBankId);
                    table.ForeignKey(
                        name: "FK_SellerBankInfos_AspNetUsers_SellerId",
                        column: x => x.SellerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SellerWallets",
                columns: table => new
                {
                    SellerWalletId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellerId = table.Column<int>(type: "int", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PendingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerWallets", x => x.SellerWalletId);
                    table.ForeignKey(
                        name: "FK_SellerWallets_AspNetUsers_SellerId",
                        column: x => x.SellerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalRequests",
                columns: table => new
                {
                    WithdrawalRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellerId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalRequests", x => x.WithdrawalRequestId);
                    table.ForeignKey(
                        name: "FK_WithdrawalRequests_AspNetUsers_SellerId",
                        column: x => x.SellerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_SellerBankInfos_SellerId",
                table: "SellerBankInfos",
                column: "SellerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerWallets_SellerId",
                table: "SellerWallets",
                column: "SellerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalRequests_SellerId",
                table: "WithdrawalRequests",
                column: "SellerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SellerBankInfos");

            migrationBuilder.DropTable(
                name: "SellerWallets");

            migrationBuilder.DropTable(
                name: "WithdrawalRequests");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "8664bee4-04aa-4ae1-a5e8-1991f8a25c0b", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7401) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "f315f974-23ea-4810-aa2d-6c9ddc282ccf", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7417) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ConcurrencyStamp", "CreatedAt" },
                values: new object[] { "2043d2d4-caa7-4a0d-87d0-acf7a1fde69c", new DateTime(2025, 5, 7, 19, 46, 56, 748, DateTimeKind.Utc).AddTicks(7420) });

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
    }
}
