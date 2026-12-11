using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PillSync.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlignDatabaseDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<TimeOnly>>(
                name: "IntakeTimes",
                table: "Medications",
                type: "time without time zone[]",
                nullable: false,
                defaultValueSql: "'{}'::time without time zone[]",
                oldClrType: typeof(List<TimeOnly>),
                oldType: "time without time zone[]",
                oldDefaultValue: new List<TimeOnly>());

            migrationBuilder.AlterColumn<bool>(
                name: "RemindersEnabled",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<List<string>>(
                name: "ChronicDiseases",
                table: "AspNetUsers",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'::text[]",
                oldClrType: typeof(List<string>),
                oldType: "text[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<TimeOnly>>(
                name: "IntakeTimes",
                table: "Medications",
                type: "time without time zone[]",
                nullable: false,
                defaultValue: new List<TimeOnly>(),
                oldClrType: typeof(List<TimeOnly>),
                oldType: "time without time zone[]",
                oldDefaultValueSql: "'{}'::time without time zone[]");

            migrationBuilder.AlterColumn<bool>(
                name: "RemindersEnabled",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<List<string>>(
                name: "ChronicDiseases",
                table: "AspNetUsers",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'::text[]");
        }
    }
}
