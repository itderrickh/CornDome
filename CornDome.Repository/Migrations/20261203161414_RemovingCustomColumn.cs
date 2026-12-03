using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CornDome.Repository.Migrations;

/// <inheritdoc />
public partial class _20261203161414_RemovingCustomColumn : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsCustomCard",
            table: "card");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsCustomCard",
            table: "card",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);
    }
}
