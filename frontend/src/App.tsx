import './App.css'
import AppLayout from './components/AppLayout'
import { Navigate, Route, Routes } from 'react-router'
import LibraryPage from './components/LibraryPage/LibraryPage'
import PlaylistListPage from './components/PlaylistListPage/PlaylistListPage'
import PlaylistPage from './components/PlaylistPage/PlaylistPage'

function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route 
          path="/"
          element={<Navigate to="/library" replace />}
        />
        <Route path="/library" element={<LibraryPage />} />
        <Route path="/playlists" element={<PlaylistListPage />} />
        <Route path="/playlists/:id" element={<PlaylistPage />} />
      </Route>
    </Routes>
  )
}

export default App
