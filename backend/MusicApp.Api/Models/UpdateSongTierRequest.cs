using MusicApp.Api.Models;

namespace MusicApp.Api.DTOs;

/// <summary>Specifies the tier to assign to a song in a playlist.</summary>
public sealed record UpdateSongTierRequest(SongTier Tier);
