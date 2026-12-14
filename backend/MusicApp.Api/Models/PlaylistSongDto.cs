using MusicApp.Api.Models;

namespace MusicApp.Api.DTOs;

public record SongInPlaylistDto(
    int Id,
    string Title,
    string Artists,
    String? Album,
    string? ArtworkUrl,
    int Duration,
    int Position,
    SongTier? Tier
);
