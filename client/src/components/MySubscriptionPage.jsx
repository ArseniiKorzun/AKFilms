import { api } from '../api.js'
import { useLoad } from '../useLoad.js'
import { datePart } from '../format.js'
import TierBadge from './TierBadge.jsx'

export default function MySubscriptionPage() {
  const me = useLoad(api.getMySubscription, [])

  if (me.loading && !me.data) return <p>Loading...</p>
  if (me.error) return <p className="message error">{me.error}</p>

  const { tier, isActive, startsAt, endsAt, daysLeft } = me.data

  return (
    <section>
      <div className="page-toolbar">
        <h2>My subscription</h2>
      </div>

      <div className="status-card">
        <div className="status-row">
          <span className="status-label">Plan</span>
          <TierBadge tier={isActive ? tier : 'Free'} />
        </div>
        <div className="status-row">
          <span className="status-label">Status</span>
          <span className={isActive ? 'status-active' : 'status-inactive'}>{isActive ? 'Active' : 'Not active'}</span>
        </div>
        {startsAt && (
          <div className="status-row">
            <span className="status-label">Started</span>
            <span>{datePart(startsAt)} (UTC)</span>
          </div>
        )}
        {endsAt && (
          <div className="status-row">
            <span className="status-label">{isActive ? 'Valid until' : 'Ended'}</span>
            <span>{datePart(endsAt)} (UTC)</span>
          </div>
        )}
        {isActive && (
          <div className="status-row">
            <span className="status-label">Days left</span>
            <span>{daysLeft}</span>
          </div>
        )}
        <a className="button-link" href="#/plans">{isActive ? 'Renew or change plan' : 'Choose a plan'}</a>
      </div>
    </section>
  )
}
