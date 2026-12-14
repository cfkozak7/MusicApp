import { useState } from "react";
import type { Playlist } from "../../types/Playlist";
import './AddPlaylistForm.css';

interface AddPlaylistFormProps {
    onAddPlaylist: (playlist: Omit<Playlist, 'id'>) => Promise<void>
}

export default function AddPlaylistForm({ onAddPlaylist }: AddPlaylistFormProps) {
    const [name, setName] = useState('');
    const [validationError, setValidationError] = useState<string | null>(null);

    async function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();

        const trimmedName = name.trim();
        if (!trimmedName) {
            setValidationError('Playlist name is required.');
            return;
        }

        try {
            await onAddPlaylist({
                name: trimmedName
            })

            setName('');
            setValidationError(null);
        } catch (error) {
            console.error('Error adding playlist:', error);
        }
    }

    return (
        <div className="add-playlist-form">
            <h2>Add Playlist</h2>
            <form className="playlist-form" onSubmit={handleSubmit}>
                <div className="playlist-form-field">
                    <label htmlFor="name">Name</label>
                    <input
                        type="text"
                        id="name"
                        name="name"
                        placeholder="Playlist Name"
                        value={name}
                        aria-invalid={validationError !== null}
                        onChange={(event) => {
                            setName(event.target.value);
                            if (validationError) {
                                setValidationError(null);
                            }
                        }}
                    />
                    {validationError && <span className="form-error" role="alert">{validationError}</span>}
                </div>
                <button className="button button-primary" type="submit">Add Playlist</button>
            </form>
        </div>
    )
}
