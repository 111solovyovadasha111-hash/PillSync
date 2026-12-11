using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PillSync.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProductInteractionCache : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "product_interaction_cache",
                columns: table => new
                {
                    product_key = table.Column<string>(type: "text", nullable: false),
                    verdict = table.Column<string>(type: "text", nullable: false),
                    evidence = table.Column<string>(type: "text", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: true),
                    parser_version = table.Column<string>(type: "text", nullable: false),
                    checked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_interaction_cache", x => x.product_key);
                    table.CheckConstraint("ck_product_interaction_cache_verdict", "\"verdict\" IN ('Forbidden', 'Limited', 'Allowed')");
                });

            migrationBuilder.CreateIndex(
                name: "ix_product_interaction_cache_expires_at",
                table: "product_interaction_cache",
                column: "expires_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "product_interaction_cache");
        }
    }
}
