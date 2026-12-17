export const playlistsChangedEvent = 'playlists-changed';

export function notifyPlaylistsChanged() {
    window.dispatchEvent(new Event(playlistsChangedEvent));
}
