import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import App from './App.jsx'
import './index.css'

// Stripe повертає користувача на /subscription/success або /subscription/cancel.
// Застосунок використовує hash-маршрути, тому переносимо шлях у хеш.
if (window.location.pathname.startsWith('/subscription/')) {
  window.location.replace(`/#${window.location.pathname}${window.location.search}`)
}

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
