namespace MusicApp.Api.DTOs;

public record PlaylistDto(int Id, string Name, string? ArtworkUrl = null);
