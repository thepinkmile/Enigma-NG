using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThePinkMile.Enigmatic.ContentApi.Migrations;

/// <inheritdoc />
public partial class _20270101025213_AddContentImages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ContentImages",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Subject = table.Column<string>(type: "TEXT", nullable: false),
                License = table.Column<string>(type: "TEXT", nullable: false),
                Attribution = table.Column<string>(type: "TEXT", nullable: false),
                SourceUrl = table.Column<string>(type: "TEXT", nullable: true),
                SourceFile = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentImages", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ContentImages_ContentVersion",
            table: "ContentImages",
            column: "ContentVersion");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContentImages");
    }
}
