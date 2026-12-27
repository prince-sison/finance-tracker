using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RequireCategoryColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Backfill first; the scaffolded empty-string default is not a valid hex color.
            migrationBuilder.Sql("""UPDATE "Categories" SET "Color" = '#64748B' WHERE "Color" IS NULL;""");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Categories",
                type: "character varying(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(7)",
                oldMaxLength: 7,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Categories",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(7)",
                oldMaxLength: 7);
        }
    }
}
