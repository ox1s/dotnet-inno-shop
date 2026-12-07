using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoShop.ProductManagement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261207142023_AddProductSpecs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SellerId",
            table: "products");

        migrationBuilder.DropColumn(
            name: "seller_avatar_url",
            table: "products");

        migrationBuilder.DropColumn(
            name: "seller_full_name",
            table: "products");

        migrationBuilder.DropColumn(
            name: "seller_rating",
            table: "products");

        migrationBuilder.AddColumn<int>(
            name: "battery_health",
            table: "products",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "color",
            table: "products",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "condition",
            table: "products",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "model",
            table: "products",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "storage_gb",
            table: "products",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "battery_health",
            table: "products");

        migrationBuilder.DropColumn(
            name: "color",
            table: "products");

        migrationBuilder.DropColumn(
            name: "condition",
            table: "products");

        migrationBuilder.DropColumn(
            name: "model",
            table: "products");

        migrationBuilder.DropColumn(
            name: "storage_gb",
            table: "products");

        migrationBuilder.AddColumn<Guid>(
            name: "SellerId",
            table: "products",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<string>(
            name: "seller_avatar_url",
            table: "products",
            type: "nvarchar(2048)",
            maxLength: 2048,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "seller_full_name",
            table: "products",
            type: "nvarchar(400)",
            maxLength: 400,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "seller_rating",
            table: "products",
            type: "float(3)",
            precision: 3,
            scale: 2,
            nullable: false,
            defaultValue: 0.0);
    }
}
