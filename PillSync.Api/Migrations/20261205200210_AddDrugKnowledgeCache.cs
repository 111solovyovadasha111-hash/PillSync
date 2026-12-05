using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PillSync.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDrugKnowledgeCache : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "meal_rule_cache",
                columns: table => new
                {
                    active_ingredient = table.Column<string>(type: "text", nullable: false),
                    relation = table.Column<string>(type: "text", nullable: false),
                    offset_minutes = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    source_url = table.Column<string>(type: "text", nullable: true),
                    parser_version = table.Column<string>(type: "text", nullable: false),
                    checked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_meal_rule_cache", x => x.active_ingredient);
                    table.CheckConstraint("ck_meal_rule_cache_offset_minutes", "\"offset_minutes\" BETWEEN 0 AND 240");
                    table.CheckConstraint("ck_meal_rule_cache_relation", "\"relation\" IN ('WithMeal', 'BeforeMeal', 'AfterMeal', 'Fasting', 'Independent', 'BeforeOrAfterMeal', 'Unknown')");
                });

            migrationBuilder.CreateTable(
                name: "pair_interaction_cache",
                columns: table => new
                {
                    pair_key = table.Column<string>(type: "text", nullable: false),
                    verdict = table.Column<string>(type: "text", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: true),
                    parser_version = table.Column<string>(type: "text", nullable: false),
                    checked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pair_interaction_cache", x => x.pair_key);
                    table.CheckConstraint("ck_pair_interaction_cache_verdict", "\"verdict\" IN ('Contraindicated', 'Caution', 'NotFound')");
                });

            migrationBuilder.CreateIndex(
                name: "ix_pair_interaction_cache_expires_at",
                table: "pair_interaction_cache",
                column: "expires_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "meal_rule_cache");

            migrationBuilder.DropTable(
                name: "pair_interaction_cache");
        }
    }
}
