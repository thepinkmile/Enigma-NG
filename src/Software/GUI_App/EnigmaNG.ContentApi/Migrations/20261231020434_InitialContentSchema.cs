using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThePinkMile.Enigmatic.ContentApi.Migrations;

/// <inheritdoc />
public partial class _20261231020434_InitialContentSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Configurations",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                VariantId = table.Column<string>(type: "TEXT", nullable: true),
                BodyMarkdown = table.Column<string>(type: "TEXT", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Configurations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Locations",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Latitude = table.Column<double>(type: "REAL", nullable: false),
                Longitude = table.Column<double>(type: "REAL", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Locations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Profiles",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Summary = table.Column<string>(type: "TEXT", nullable: false),
                WhenText = table.Column<string>(type: "TEXT", nullable: false),
                WhereText = table.Column<string>(type: "TEXT", nullable: false),
                Latitude = table.Column<double>(type: "REAL", nullable: true),
                Longitude = table.Column<double>(type: "REAL", nullable: true),
                ImagePath = table.Column<string>(type: "TEXT", nullable: true),
                ImageCaption = table.Column<string>(type: "TEXT", nullable: true),
                BodyMarkdown = table.Column<string>(type: "TEXT", nullable: false),
                RelatedIds = table.Column<string>(type: "TEXT", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TimelineEvents",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                WhenText = table.Column<string>(type: "TEXT", nullable: false),
                SortKey = table.Column<string>(type: "TEXT", nullable: true),
                WhereText = table.Column<string>(type: "TEXT", nullable: false),
                Latitude = table.Column<double>(type: "REAL", nullable: true),
                Longitude = table.Column<double>(type: "REAL", nullable: true),
                BodyMarkdown = table.Column<string>(type: "TEXT", nullable: false),
                RelatedIds = table.Column<string>(type: "TEXT", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TimelineEvents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Topics",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Summary = table.Column<string>(type: "TEXT", nullable: false),
                WhenText = table.Column<string>(type: "TEXT", nullable: false),
                WhereText = table.Column<string>(type: "TEXT", nullable: false),
                ImagePath = table.Column<string>(type: "TEXT", nullable: true),
                ImageCaption = table.Column<string>(type: "TEXT", nullable: true),
                BodyMarkdown = table.Column<string>(type: "TEXT", nullable: false),
                SectionsJson = table.Column<string>(type: "TEXT", nullable: false),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Topics", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TopicReferences",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TopicId = table.Column<string>(type: "TEXT", nullable: false),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                Citation = table.Column<string>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", nullable: true),
                SourceFile = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TopicReferences", x => x.Id);
                table.ForeignKey(
                    name: "FK_TopicReferences_Topics_TopicId",
                    column: x => x.TopicId,
                    principalTable: "Topics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Configurations_ContentVersion",
            table: "Configurations",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_Locations_ContentVersion",
            table: "Locations",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_ContentVersion",
            table: "Profiles",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_ContentVersion",
            table: "TimelineEvents",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_TimelineEvents_SortKey",
            table: "TimelineEvents",
            column: "SortKey");

        migrationBuilder.CreateIndex(
            name: "IX_TopicReferences_TopicId_Ordinal",
            table: "TopicReferences",
            columns: new[] { "TopicId", "Ordinal" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Topics_ContentVersion",
            table: "Topics",
            column: "ContentVersion");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Configurations");

        migrationBuilder.DropTable(
            name: "Locations");

        migrationBuilder.DropTable(
            name: "Profiles");

        migrationBuilder.DropTable(
            name: "TimelineEvents");

        migrationBuilder.DropTable(
            name: "TopicReferences");

        migrationBuilder.DropTable(
            name: "Topics");
    }
}
