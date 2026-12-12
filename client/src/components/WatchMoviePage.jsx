import { api } from '../api.js'
import { useLoad } from '../useLoad.js'
import TierBadge from './TierBadge.jsx'

export default function WatchMoviePage({ movieId }) {
  const movie = useLoad(() => api.getWatchMovie(movieId), [movieId])

  if (movie.loading && !movie.data && !movie.error) return <p>Loading...</p>

  if (movie.status === 404) {
    return (
      <section className="watch-page">
        <a className="back-link" href="#/available">← Watch</a>
        <p className="message error">Film not found.</p>
      </section>
    )
  }

  if (movie.status === 403) {
    return (
      <section className="watch-page">
        <a className="back-link" href="#/available">← Watch</a>
        <div className="upgrade-box">
          <h2>Subscription required</h2>
          <p>{movie.error}</p>
          <a className="button-link" href="#/plans">See plans</a>
        </div>
      </section>
    )
  }

  if (movie.error) return <p className="message error">{movie.error}</p>

  const { title, director, runtime, releaseYear, genre, description, requiredTier, movieUrl } = movie.data

  return (
    <section className="watch-page">
      <a className="back-link" href="#/available">← Watch</a>
      <div className="page-toolbar">
        <div className="movie-hero">
          <h2>{title}</h2>
          <p className="movie-meta">
            by {director} · {runtime} min{releaseYear > 0 && ` · ${releaseYear}`}{genre && ` · ${genre}`}
          </p>
        </div>
        <TierBadge tier={requiredTier} />
      </div>
      {description && <p className="movie-description">{description}</p>}
      {movieUrl
        ? <a className="button-link" href={movieUrl} target="_blank" rel="noreferrer">▶ Watch now</a>
        : <p className="hint">No video link is set for this film.</p>}
    </section>
  )
}
