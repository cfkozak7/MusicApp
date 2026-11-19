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

    // likely delete later; cleaner to use attribute in PlaylistSong.cs to define primary key
    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     modelBuilder.Entity<PlaylistSong>().HasKey(ps => new { ps.PlaylistId, ps.SongId });
        
    //     // Unnecessary - added for clarity
    //     modelBuilder.Entity<PlaylistSong>().HasOne(playlistSong => playlistSong.Song).WithMany(song => song.PlaylistSongs).HasForeignKey(playlistSong => playlistSong.SongId);
    //     modelBuilder.Entity<PlaylistSong>().HasOne(playlistSong => playlistSong.Playlist).WithMany(playlist => playlist.PlaylistSongs).HasForeignKey(playlistSong => playlistSong.PlaylistId);
    // }

}