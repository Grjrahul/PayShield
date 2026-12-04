using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayShield.Migrations;

/// <inheritdoc />
public partial class _20261204060555_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CustomerWallets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                WalletNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                HolderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Balance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DailyLimit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerWallets", x => x.Id);
                table.CheckConstraint("CK_CustomerWallets_Balance", "[Balance] >= 0");
                table.CheckConstraint("CK_CustomerWallets_DailyLimit", "[DailyLimit] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "Merchants",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MerchantCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                BusinessName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RiskTier = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Merchants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PaymentTransactions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TransactionRef = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CustomerWalletId = table.Column<int>(type: "int", nullable: false),
                MerchantId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                PaymentMode = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                RiskScore = table.Column<int>(type: "int", nullable: false),
                Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaymentTransactions", x => x.Id);
                table.CheckConstraint("CK_PaymentTransactions_Amount", "[Amount] >= 0");
                table.CheckConstraint("CK_PaymentTransactions_RiskScore", "[RiskScore] >= 0");
                table.ForeignKey(
                    name: "FK_PaymentTransactions_CustomerWallets_CustomerWalletId",
                    column: x => x.CustomerWalletId,
                    principalTable: "CustomerWallets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PaymentTransactions_Merchants_MerchantId",
                    column: x => x.MerchantId,
                    principalTable: "Merchants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerWallets_Email",
            table: "CustomerWallets",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomerWallets_WalletNumber",
            table: "CustomerWallets",
            column: "WalletNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PaymentTransactions_CustomerWalletId",
            table: "PaymentTransactions",
            column: "CustomerWalletId");

        migrationBuilder.CreateIndex(
            name: "IX_PaymentTransactions_Dasboard_Covering",
            table: "PaymentTransactions",
            columns: new[] { "Status", "PaymentMode", "CreatedAt" })
            .Annotation("SqlServer:Include", new[] { "TransactionRef", "Amount", "RiskScore", "MerchantId", "CustomerWalletId" });

        migrationBuilder.CreateIndex(
            name: "IX_PaymentTransactions_MerchantId",
            table: "PaymentTransactions",
            column: "MerchantId");

        migrationBuilder.CreateIndex(
            name: "IX_PaymentTransactions_TransactionRef",
            table: "PaymentTransactions",
            column: "TransactionRef",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PaymentTransactions");

        migrationBuilder.DropTable(
            name: "CustomerWallets");

        migrationBuilder.DropTable(
            name: "Merchants");
    }
}
