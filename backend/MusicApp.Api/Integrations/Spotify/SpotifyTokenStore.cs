using Microsoft.EntityFrameworkCore;
using MusicApp.Api.Data;
using MusicApp.Api.Models;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyTokenStore
{
    private const int LocalConnectionId = 1;
    private readonly MusicAppContext _database;

    public SpotifyTokenStore(MusicAppContext database)
    {
        _database = database;
    }

    public async Task SaveAsync(SpotifyToken token, CancellationToken cancellationToken = default)
    {
        var connection = await _database.SpotifyConnections
            .SingleOrDefaultAsync(
                storedConnection => storedConnection.Id == LocalConnectionId,
                cancellationToken);

        if (connection is null)
        {
            if (token.RefreshToken is null)
            {
                throw new InvalidOperationException(
                    "A new Spotify connection requires a refresh token.");
            }

            connection = new SpotifyConnection
            {
                Id = LocalConnectionId
            };

            _database.SpotifyConnections.Add(connection);
        }

        connection.AccessToken = token.AccessToken;
        connection.AccessTokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(token.ExpiresIn);
        connection.Scope = token.Scope;

        if (token.RefreshToken is not null)
        {
            connection.RefreshToken = token.RefreshToken;
        }

        await _database.SaveChangesAsync(cancellationToken);
    }

    public async Task<SpotifyToken?> GetAsync(CancellationToken cancellationToken = default)
    {
        var connection = await _database.SpotifyConnections
            .AsNoTracking()
            .SingleOrDefaultAsync(
                storedConnection => storedConnection.Id == LocalConnectionId,
                cancellationToken);

        return connection is null
            ? null
            : new SpotifyToken(
                connection.AccessToken,
                connection.RefreshToken,
                Math.Max(
                    0,
                    (int)(connection.AccessTokenExpiresAt - DateTimeOffset.UtcNow).TotalSeconds),
                connection.Scope);
    }
}
