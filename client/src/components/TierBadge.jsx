export default function TierBadge({ tier }) {
  const name = tier ?? 'Free'
  return <span className={`tier-badge tier-${name.toLowerCase()}`}>{name}</span>
}
