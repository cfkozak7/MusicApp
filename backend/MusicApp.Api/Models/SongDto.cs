namespace MusicApp.Api.DTOs;

public record SongDto(
    int Id,
    string Title,
    string Artists,
    string? Album,
    string? ArtworkUrl,
    int Duration
);
