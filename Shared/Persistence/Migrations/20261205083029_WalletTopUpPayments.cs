using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotNetSkeleton.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WalletTopUpPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_wallet_transactions_wallet_id",
                table: "wallet_transactions");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "wallets",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "wallets",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "code",
                table: "payment_methods",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE wallets SET created_at = NOW(), updated_at = NOW()");
            migrationBuilder.Sql("UPDATE payment_methods SET code = CASE WHEN lower(name) = 'momo' THEN 'MOMO' WHEN lower(name) = 'vnpay' THEN 'VNPAY' ELSE 'LEGACY_' || id::text END");

            migrationBuilder.CreateIndex(
                name: "IX_wallet_transactions_wallet_id_created_at",
                table: "wallet_transactions",
                columns: new[] { "wallet_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_topup_orders_order_code",
                table: "topup_orders",
                column: "order_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_payment_methods_code",
                table: "payment_methods",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_wallet_transactions_wallet_id_created_at",
                table: "wallet_transactions");

            migrationBuilder.DropIndex(
                name: "IX_topup_orders_order_code",
                table: "topup_orders");

            migrationBuilder.DropIndex(
                name: "IX_payment_methods_code",
                table: "payment_methods");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "wallets");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "wallets");

            migrationBuilder.DropColumn(
                name: "code",
                table: "payment_methods");

            migrationBuilder.CreateIndex(
                name: "IX_wallet_transactions_wallet_id",
                table: "wallet_transactions",
                column: "wallet_id");
        }
    }
}
