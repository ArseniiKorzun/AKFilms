import { api } from '../api.js'
import { useLoad } from '../useLoad.js'
import MovieCard from './MovieCard.jsx'

export default function AvailableMoviesPage() {
  const movies = useLoad(api.getAvailableMovies, [])

  return (
    <section>
      <div className="page-toolbar">
        <h2>Watch</h2>
        <a className="button-link" href="#/plans">Plans</a>
      </div>
      <p className="hint">Films available with your current subscription.</p>

      {movies.error && <p className="message error">{movies.error}</p>}
      {movies.loading && !movies.data ? (
        <p>Loading...</p>
      ) : movies.data?.length === 0 ? (
        <p className="empty">No films are available yet.</p>
      ) : (
        <div className="movies-grid">
          {movies.data?.map((m) => <MovieCard key={m.id} movie={m} href={`#/watch/${m.id}`} />)}
        </div>
      )}
    </section>
  )
}
