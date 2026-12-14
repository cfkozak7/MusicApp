using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicApp.Api.Migrations;

/// <inheritdoc />
public partial class _20261208193405_AddSpotifyConnection : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SpotifyConnections",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AccessToken = table.Column<string>(type: "TEXT", nullable: false),
                RefreshToken = table.Column<string>(type: "TEXT", nullable: false),
                AccessTokenExpiresAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                Scope = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpotifyConnections", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SpotifyConnections");
    }
}
