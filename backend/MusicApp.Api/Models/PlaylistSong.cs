using Microsoft.EntityFrameworkCore;

namespace MusicApp.Api.Models;

[PrimaryKey(nameof(PlaylistId), nameof(SongId))]
public class PlaylistSong
{
    public int PlaylistId { get; set; }
    public Playlist Playlist { get; set; } = null!;

    public int SongId { get; set; }
    public Song Song { get; set; } = null!;

    public int Position { get; set; }
    public SongTier? Tier { get; set; }
}
