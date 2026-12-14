using System.Text.Json.Serialization;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyPlaylistPage
{
    [JsonPropertyName("href")]
    public string Href { get; set; } = string.Empty;

    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("offset")]
    public int Offset { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("items")]
    public List<SpotifyPlaylist> Items { get; set; } = [];
}

public sealed class SpotifyPlaylist
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("public")]
    public bool? IsPublic { get; set; }

    [JsonPropertyName("collaborative")]
    public bool IsCollaborative { get; set; }

    [JsonPropertyName("owner")]
    public SpotifyPlaylistOwner? Owner { get; set; }

    [JsonPropertyName("tracks")]
    public SpotifyPlaylistTrackSummary? Tracks { get; set; }

    [JsonPropertyName("items")]
    public SpotifyPlaylistTrackSummary? Items { get; set; }

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; } = [];
}

public sealed class SpotifyPlaylistOwner
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
}

public sealed class SpotifyPlaylistTrackSummary
{
    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public sealed class SpotifyPlaylistItemsPage
{
    [JsonPropertyName("href")]
    public string Href { get; set; } = string.Empty;

    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("offset")]
    public int Offset { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("items")]
    public List<SpotifyPlaylistItem> Items { get; set; } = [];
}

public sealed class SpotifyPlaylistItem
{
    [JsonPropertyName("added_at")]
    public DateTimeOffset? AddedAt { get; set; }

    [JsonPropertyName("is_local")]
    public bool IsLocal { get; set; }

    [JsonPropertyName("item")]
    public SpotifyTrack? Item { get; set; }
}

public sealed class SpotifyTrack
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("duration_ms")]
    public int DurationMilliseconds { get; set; }

    [JsonPropertyName("artists")]
    public List<SpotifyArtist> Artists { get; set; } = [];

    [JsonPropertyName("album")]
    public SpotifyAlbum? Album { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }
}

public sealed class SpotifyArtist
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class SpotifyAlbum
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; } = [];
}

public sealed class SpotifyImage
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}
