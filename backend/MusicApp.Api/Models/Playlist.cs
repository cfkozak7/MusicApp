namespace MusicApp.Api.Models;

public class Playlist
{
    public int Id { get; set; }
    public string? SpotifyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ArtworkUrl { get; set; }

    public List<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
}
