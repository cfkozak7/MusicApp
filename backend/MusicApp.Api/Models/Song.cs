namespace MusicApp.Api.Models;

public class Song
{
    public int Id { get; set; }
    public string? SpotifyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Artists { get; set; } = string.Empty;
    public string? Album { get; set; } = string.Empty;
    public string? ArtworkUrl { get; set; }
    public int Duration { get; set; }
    public List<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
}
