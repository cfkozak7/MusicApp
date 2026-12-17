# Music Tiers

Music Tiers is a full-stack music library application for organizing songs and ranking them in a drag-and-drop interface.

![Tier List Creator](TierListCreator.png)

## Features

- Add, edit, and delete songs in a personal music library.
- Create, edit, and delete playlists.
- Add library songs to playlists.
- Connect to Spotify using OAuth authorization code flow and import playlists with track metadata.
- Assign songs within a playlist to the following familiar tiers: S, A, B, C, D, and F.
- Rank the same song differently in different playlists; tier assignments are specific to each playlist.
- Move songs between tiers using native browser drag and drop.

## Current scope

Music Tiers is a local, single-user application with one music library. Spotify configuration is optional; you can manage songs, playlists, and tier rankings without it.

## Screenshots

### Songs

Manage songs and search the library by title.

![Song List](SongList.png)

### Playlists and Spotify Import

Create playlists and import playlists from a connected Spotify account.

![Playlist List](PlaylistList.png)

## Technologies Used

### Frontend

- React
- TypeScript
- Vite
- React Router
- Vitest
- React Testing Library

### Backend

- ASP.NET Core minimal APIs
- .NET 11
- Entity Framework Core
- SQLite
- xUnit
- ASP.NET Core `WebApplicationFactory` integration testing

## Project structure

```text
MusicTiers/
├── backend/
│   ├── MusicApp.Api/          ASP.NET Core API and EF Core data layer
│   └── MusicApp.Api.Tests/    Backend integration tests
├── frontend/                  React and TypeScript client
└── README.md
```

## Prerequisites

- .NET 11 SDK
- Node.js and npm (frontend builds and tests verified with Node.js 24.20.0)
- A Spotify Developer application (if you would like to import playlists from Spotify)

## Running locally

The commands below use PowerShell and `npm.cmd` on Windows. On macOS or Linux, use `npm` instead of `npm.cmd`. Run each section from the repository root unless otherwise noted.

### Initialize the database

Install the EF Core CLI if it is not already installed:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
```

Then restore the backend dependencies and apply the migrations from the backend project directory:

```powershell
cd backend/MusicApp.Api
dotnet restore
dotnet ef database update
```

This creates the local SQLite database in the backend project directory. Run the migration command from this directory so it uses the same database location as the backend. The database is excluded from Git.

### Start the backend

From the repository root:

```powershell
dotnet run --project backend/MusicApp.Api
```

The API runs at `http://localhost:5260`.

### Start the frontend

In a second terminal:

```powershell
cd frontend
npm.cmd install
npm.cmd run dev
```

Open the URL printed by Vite, normally `http://localhost:5173`.

## Spotify configuration

The Spotify client secret should not be committed to the repository. Configure it with .NET user secrets from the backend project directory:

```powershell
cd backend/MusicApp.Api
dotnet user-secrets set "Spotify:ClientId" "your-client-id"
dotnet user-secrets set "Spotify:ClientSecret" "your-client-secret"
```

Register this callback URL in the Spotify Developer Dashboard:

```text
http://127.0.0.1:5260/api/spotify/callback
```

Development defaults like the callback URL, frontend URL, and requested scopes are stored in `backend/MusicApp.Api/appsettings.Development.json`. The client secret is supplied separately through user secrets at runtime.

## Testing and validation

### Frontend tests

```powershell
cd frontend
npm.cmd test
npm.cmd run build
npm.cmd run lint
```

### Backend tests

From the repository root:

```powershell
dotnet test backend/MusicApp.Api.Tests
```

Backend integration tests run the API in an in-memory test host and replace the production database with an isolated in-memory SQLite database.

## API capabilities

The backend exposes endpoints for:

- Songs: list, create, update, and delete.
- Playlists: list, create, update, and delete.
- Playlist membership: add, list, update, and remove songs.
- Song tiers: assign or clear a song’s tier within a playlist.
- Spotify: begin authorization, receive callback, list Spotify playlists, and import a selected playlist.
