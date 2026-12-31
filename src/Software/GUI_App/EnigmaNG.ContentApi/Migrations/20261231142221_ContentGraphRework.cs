using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThePinkMile.Enigmatic.ContentApi.Migrations;

/// <inheritdoc />
public partial class _20261231142221_ContentGraphRework : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TopicReferences");

        migrationBuilder.AddColumn<string>(
            name: "RelatedIds",
            table: "Topics",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "SourceFile",
            table: "Topics",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Achievements",
            table: "Profiles",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "BirthDate",
            table: "Profiles",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeathDate",
            table: "Profiles",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ContentLinks",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                SourceType = table.Column<string>(type: "TEXT", nullable: false),
                SourceId = table.Column<string>(type: "TEXT", nullable: false),
                Kind = table.Column<string>(type: "TEXT", nullable: false),
                TargetType = table.Column<string>(type: "TEXT", nullable: false),
                TargetId = table.Column<string>(type: "TEXT", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: true),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentLinks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ContentReferences",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                EntityType = table.Column<string>(type: "TEXT", nullable: false),
                EntityId = table.Column<string>(type: "TEXT", nullable: false),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                Citation = table.Column<string>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", nullable: true),
                License = table.Column<string>(type: "TEXT", nullable: true),
                Note = table.Column<string>(type: "TEXT", nullable: true),
                SourceFile = table.Column<string>(type: "TEXT", nullable: true),
                ContentVersion = table.Column<int>(type: "INTEGER", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentReferences", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ContentLinks_ContentVersion",
            table: "ContentLinks",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_ContentLinks_SourceType_SourceId",
            table: "ContentLinks",
            columns: new[] { "SourceType", "SourceId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentLinks_SourceType_SourceId_TargetType_TargetId_Kind",
            table: "ContentLinks",
            columns: new[] { "SourceType", "SourceId", "TargetType", "TargetId", "Kind" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContentLinks_TargetType_TargetId",
            table: "ContentLinks",
            columns: new[] { "TargetType", "TargetId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentReferences_ContentVersion",
            table: "ContentReferences",
            column: "ContentVersion");

        migrationBuilder.CreateIndex(
            name: "IX_ContentReferences_EntityType_EntityId",
            table: "ContentReferences",
            columns: new[] { "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_ContentReferences_EntityType_EntityId_Ordinal",
            table: "ContentReferences",
            columns: new[] { "EntityType", "EntityId", "Ordinal" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContentLinks");

        migrationBuilder.DropTable(
            name: "ContentReferences");

        migrationBuilder.DropColumn(
            name: "RelatedIds",
            table: "Topics");

        migrationBuilder.DropColumn(
            name: "SourceFile",
            table: "Topics");

        migrationBuilder.DropColumn(
            name: "Achievements",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "BirthDate",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "DeathDate",
            table: "Profiles");

        migrationBuilder.CreateTable(
            name: "TopicReferences",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Citation = table.Column<string>(type: "TEXT", nullable: false),
                Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                SourceFile = table.Column<string>(type: "TEXT", nullable: true),
                TopicId = table.Column<string>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", nullable: true)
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
            name: "IX_TopicReferences_TopicId_Ordinal",
            table: "TopicReferences",
            columns: new[] { "TopicId", "Ordinal" },
            unique: true);
    }
}
