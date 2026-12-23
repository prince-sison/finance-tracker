using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Finance.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedAt", "IsActive", "Name", "Type" },
                values: new object[,]
                {
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1001"), "#22C55E", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Salary", 0 },
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1002"), "#64748B", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Other", 0 },
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1003"), "#F97316", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Food", 1 },
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1004"), "#3B82F6", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Transportation", 1 },
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1005"), "#EF4444", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Bills", 1 },
                    { new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1006"), "#64748B", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Other", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1006"));
        }
    }
}
