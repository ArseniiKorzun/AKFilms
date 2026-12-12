import { useEffect, useState } from 'react'
import { api } from '../api.js'
import { useLoad } from '../useLoad.js'
import { datePart } from '../format.js'
import TierBadge from './TierBadge.jsx'

// Stripe повертає на /subscription/success?session_id=cs_...
const sessionIdFromUrl = () => new URLSearchParams(window.location.hash.split('?')[1] ?? '').get('session_id')

// result: 'success' або 'cancel' після повернення зі Stripe Checkout
export default function PlansPage({ result }) {
  const plans = useLoad(api.getPlans, [])
  const me = useLoad(api.getMySubscription, [])
  const [busyPlanId, setBusyPlanId] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    if (result !== 'success') return
    const sessionId = sessionIdFromUrl()
    if (sessionId) {
      // Сервер сам перевіряє оплату у Stripe і активує підписку.
      api.confirmCheckout(sessionId)
        .then(() => me.reload())
        .catch((err) => setError(err.message))
      return
    }
    // Без session_id чекаємо, поки webhook активує підписку.
    let attempts = 0
    const timer = setInterval(() => {
      attempts += 1
      me.reload()
      if (attempts >= 10) clearInterval(timer)
    }, 1500)
    return () => clearInterval(timer)
  }, [result])

  const buy = async (plan) => {
    setError(null)
    setBusyPlanId(plan.id)
    try {
      const { url } = await api.checkout(plan.id)
      window.location.href = url
    } catch (err) {
      setError(err.message)
      setBusyPlanId(null)
    }
  }

  const active = me.data?.isActive ? me.data : null

  return (
    <section>
      <div className="page-toolbar">
        <h2>Subscription plans</h2>
      </div>

      {result === 'success' && !active && <p className="message success">Payment received. Your subscription is being activated…</p>}
      {result === 'success' && active && <p className="message success">Subscription active until {datePart(active.endsAt)}.</p>}
      {result === 'cancel' && <p className="message error">Payment was cancelled. Your subscription was not changed.</p>}
      {error && <p className="message error">{error}</p>}
      {plans.error && <p className="message error">{plans.error}</p>}

      {plans.loading && !plans.data ? (
        <p>Loading plans...</p>
      ) : (
        <div className="plans-grid">
          {plans.data?.map((plan) => {
            const isCurrent = active && active.tier === plan.tier
            return (
              <div key={plan.id} className={`plan-card${isCurrent ? ' current' : ''}`}>
                <TierBadge tier={plan.tier} />
                <h3>{plan.name}</h3>
                <p className="plan-price">
                  {plan.price > 0 ? `$${Number(plan.price).toFixed(2)}` : 'Free'}
                  {plan.price > 0 && <small> / {plan.durationDays} days</small>}
                </p>
                <p className="plan-note">
                  {plan.tier === 'Free' && 'Free films only.'}
                  {plan.tier === 'Standard' && 'Free and Standard films.'}
                  {plan.tier === 'Premium' && 'All films, including Premium.'}
                </p>
                {plan.price > 0 && (
                  <button disabled={busyPlanId !== null} onClick={() => buy(plan)}>
                    {busyPlanId === plan.id ? 'Redirecting…' : isCurrent ? 'Renew' : 'Subscribe'}
                  </button>
                )}
                {isCurrent && <p className="hint">Your current plan</p>}
              </div>
            )
          })}
        </div>
      )}
    </section>
  )
}
