using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicApp.Api.Migrations;

/// <inheritdoc />
public partial class _20261209161521_AddSpotifyMetadata : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Artist",
            table: "Songs",
            newName: "Artists");

        migrationBuilder.AddColumn<string>(
            name: "ArtworkUrl",
            table: "Songs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SpotifyId",
            table: "Songs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ArtworkUrl",
            table: "Playlists",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SpotifyId",
            table: "Playlists",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Songs_SpotifyId",
            table: "Songs",
            column: "SpotifyId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Playlists_SpotifyId",
            table: "Playlists",
            column: "SpotifyId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Songs_SpotifyId",
            table: "Songs");

        migrationBuilder.DropIndex(
            name: "IX_Playlists_SpotifyId",
            table: "Playlists");

        migrationBuilder.DropColumn(
            name: "ArtworkUrl",
            table: "Songs");

        migrationBuilder.DropColumn(
            name: "SpotifyId",
            table: "Songs");

        migrationBuilder.DropColumn(
            name: "ArtworkUrl",
            table: "Playlists");

        migrationBuilder.DropColumn(
            name: "SpotifyId",
            table: "Playlists");

        migrationBuilder.RenameColumn(
            name: "Artists",
            table: "Songs",
            newName: "Artist");
    }
}
