using Microsoft.EntityFrameworkCore;
using MusicApp.Api.Models;

namespace MusicApp.Api.Data;

public class MusicAppContext : DbContext
{
    public MusicAppContext(DbContextOptions<MusicAppContext> options) : base(options)
    {
    }

    public DbSet<Song> Songs { get; set; }
    public DbSet<Playlist> Playlists { get; set; }
    public DbSet<PlaylistSong> PlaylistSongs { get; set; }
    public DbSet<SpotifyConnection> SpotifyConnections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Song>()
            .HasIndex(song => song.SpotifyId)
            .IsUnique();

        modelBuilder.Entity<Playlist>()
            .HasIndex(playlist => playlist.SpotifyId)
            .IsUnique();
    }

}
