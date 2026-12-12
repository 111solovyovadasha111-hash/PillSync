using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PillSync.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReleaseFormToMealRuleCache : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_meal_rule_cache",
                table: "meal_rule_cache");

            migrationBuilder.AddColumn<string>(
                name: "release_form",
                table: "meal_rule_cache",
                type: "text",
                nullable: false,
                defaultValue: "Unknown");

            migrationBuilder.AddPrimaryKey(
                name: "PK_meal_rule_cache",
                table: "meal_rule_cache",
                columns: new[] { "active_ingredient", "release_form" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_meal_rule_cache",
                table: "meal_rule_cache");

            migrationBuilder.DropColumn(
                name: "release_form",
                table: "meal_rule_cache");

            migrationBuilder.AddPrimaryKey(
                name: "PK_meal_rule_cache",
                table: "meal_rule_cache",
                column: "active_ingredient");
        }
    }
}
