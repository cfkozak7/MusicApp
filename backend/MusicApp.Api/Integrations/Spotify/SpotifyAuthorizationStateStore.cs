using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyAuthorizationStateStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _states = new();

    public string Create()
    {
        var state = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        _states[state] = DateTimeOffset.UtcNow.AddMinutes(10);
        return state;
    }

    public bool TryConsume(string state)
    {
        if (!_states.TryRemove(state, out var expiresAt))
        {
            return false;
        }

        return expiresAt > DateTimeOffset.UtcNow;
    }
}
