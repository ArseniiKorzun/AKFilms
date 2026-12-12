import { useState } from 'react'
import TierBadge from './TierBadge.jsx'

export default function MovieCard({ movie, onRemove, href }) {
  const [imageFailed, setImageFailed] = useState(false)
  const showImage = movie.photoPath && !imageFailed

  return (
    <div className="movie-card">
      <div className="movie-poster">
        {showImage
          ? <img src={movie.photoPath} alt={movie.title} onError={() => setImageFailed(true)} />
          : <span className="poster-placeholder">🎞️</span>}
        <span className="runtime-badge">{movie.runtime} min</span>
      </div>
      <div className="movie-body">
        <h3 className="movie-title"><a href={href ?? `#/movies/${movie.id}`}>{movie.title}</a></h3>
        <p className="movie-meta">by {movie.director}</p>
        {movie.requiredTier && movie.requiredTier !== 'Free' && <TierBadge tier={movie.requiredTier} />}
        {movie.description && <p className="movie-description">{movie.description}</p>}
      </div>
      {onRemove && <button className="remove" onClick={onRemove}>Remove ✕</button>}
    </div>
  )
}
