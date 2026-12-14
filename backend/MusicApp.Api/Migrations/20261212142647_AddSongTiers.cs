using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicApp.Api.Migrations;

/// <inheritdoc />
public partial class _20261212142647_AddSongTiers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Tier",
            table: "PlaylistSongs",
            type: "INTEGER",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Tier",
            table: "PlaylistSongs");
    }
}
