import { useEffect, useState, type FormEvent } from 'react'
import './App.css'

const API_BASE_URL = (
  import.meta.env.VITE_API_BASE_URL || 'https://backend-new2027-g3afd9azfvfvfjfu.centralindia-01.azurewebsites.net'
).replace(/\/$/, '')

const celebrationDate = new Date('2027-01-01T00:00:00')

function getTimeLeft() {
  const difference = Math.max(0, celebrationDate.getTime() - Date.now())

  return {
    days: Math.floor(difference / 86_400_000),
    hours: Math.floor((difference / 3_600_000) % 24),
    minutes: Math.floor((difference / 60_000) % 60),
    seconds: Math.floor((difference / 1_000) % 60),
  }
}

function App() {
  const [timeLeft, setTimeLeft] = useState(getTimeLeft)
  const [rsvpStatus, setRsvpStatus] = useState<'idle' | 'submitting' | 'success' | 'error'>('idle')
  const [rsvpMessage, setRsvpMessage] = useState('')

  useEffect(() => {
    const timer = window.setInterval(() => setTimeLeft(getTimeLeft()), 1000)
    return () => window.clearInterval(timer)
  }, [])

  async function handleRsvpSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = event.currentTarget
    const formData = new FormData(form)

    setRsvpStatus('submitting')
    setRsvpMessage('')

    try {
      const response = await fetch(`${API_BASE_URL}/api/rsvps`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          fullName: formData.get('fullName'),
          email: formData.get('email'),
          guestCount: Number(formData.get('guestCount')),
        }),
      })
      const result = await response.json().catch(() => ({})) as { id?: string; title?: string; detail?: string }

      if (!response.ok) {
        throw new Error(result.detail ?? result.title ?? 'We could not save your RSVP. Please try again.')
      }

      setRsvpStatus('success')
      setRsvpMessage('Your reservation is confirmed.')
      form.reset()
    } catch (error) {
      setRsvpStatus('error')
      setRsvpMessage(error instanceof Error ? error.message : 'We could not save your RSVP. Please try again.')
    }
  }

  const countdown = [
    { value: timeLeft.days, label: 'Days' },
    { value: timeLeft.hours, label: 'Hours' },
    { value: timeLeft.minutes, label: 'Minutes' },
    { value: timeLeft.seconds, label: 'Seconds' },
  ]

  return (
    <main>
      <header className="site-header">
        <a className="wordmark" href="#home" aria-label="The Grand Hour home">
          <span className="wordmark-mark" aria-hidden="true">✳</span>
          <span>THE GRAND HOUR<small>NEW YEAR’S EVE · 2026</small></span>
        </a>
        <nav className="main-nav" aria-label="Main navigation">
          <a href="#experience">The experience</a>
          <a href="#programme">Programme</a>
          <a href="#venue">The venue</a>
        </nav>
        <a className="header-link" href="#invitation">The evening awaits <span>↗</span></a>
      </header>

      <section className="hero" id="home">
        <div className="hero-grain" aria-hidden="true" />
        <div className="hero-orbit orbit-one" aria-hidden="true" />
        <div className="hero-orbit orbit-two" aria-hidden="true" />
        <div className="firework firework-left" aria-hidden="true"><i /><i /><i /><i /><i /><i /><i /><i /></div>
        <div className="firework firework-right" aria-hidden="true"><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /></div>
        <div className="hero-content">
          <p className="eyebrow"><span /> A CITY-WIDE CELEBRATION <span /></p>
          <h1>One last night<br />before <em>everything.</em></h1>
          <p className="hero-copy">Gather beneath a thousand lights. Raise a glass to all we’ve been — and all that’s waiting.</p>
          <div className="hero-actions">
            <a className="button button-gold" href="#experience">Discover the evening <span>↓</span></a>
            <a className="text-link" href="#programme">Explore the programme <span>↗</span></a>
          </div>
        </div>
        <div className="hero-year" aria-label="Welcoming 2027">
          <span className="year-caption">THE NIGHT WE WELCOME</span>
          <strong>20<span>27</span></strong>
          <span className="year-caption year-bottom">A NEW CHAPTER BEGINS</span>
        </div>
        <div className="hero-footer">
          <span>31 DECEMBER 2026</span>
          <span className="footer-center"><i /> THE COUNTDOWN TO A NEW BEGINNING <i /></span>
          <span>DOORS OPEN 7:00 PM</span>
        </div>
      </section>

      <section className="countdown-band" aria-label="Countdown to the new year">
        <div className="countdown-intro">
          <span className="eyebrow eyebrow-dark">THE MOMENT IS NEAR</span>
          <p>Until the first sunrise<br />of <em>2027</em></p>
        </div>
        <div className="countdown" aria-live="off">
          {countdown.map(({ value, label }) => (
            <div className="countdown-unit" key={label}>
              <span className="countdown-value">{String(value).padStart(2, '0')}</span>
              <span className="countdown-label">{label}</span>
            </div>
          ))}
        </div>
        <span className="countdown-sparkle" aria-hidden="true">✳</span>
      </section>

      <section className="experience section-shell" id="experience">
        <div className="section-heading">
          <span className="eyebrow eyebrow-dark">A NIGHT TO REMEMBER</span>
          <h2>More than a moment.<br /><em>A memory in the making.</em></h2>
        </div>
        <div className="experience-grid">
          <div className="experience-art" role="img" aria-label="Illustrated midnight sky above a city at New Year's">
            <div className="art-moon" />
            <div className="art-spark art-spark-one">✳</div>
            <div className="art-spark art-spark-two">✦</div>
            <div className="art-spark art-spark-three">✧</div>
            <div className="art-skyline"><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /></div>
            <span className="art-caption">MIDNIGHT, TOGETHER</span>
          </div>
          <div className="experience-copy">
            <p className="lead">An entire city becomes your ballroom.</p>
            <p>From the first champagne pour to the final notes beneath the fireworks, welcome the new year in a celebration made for sharing. A little timeless, a little unexpected — and entirely unforgettable.</p>
            <a className="inline-link" href="#programme">A glimpse of the evening <span>↗</span></a>
            <div className="experience-note">
              <span className="note-icon">✳</span>
              <span>ONE CITY. ONE MIDNIGHT.<br /><strong>A THOUSAND REASONS TO CELEBRATE.</strong></span>
            </div>
          </div>
        </div>
      </section>

      <section className="programme" id="programme">
        <div className="programme-inner">
          <div className="programme-intro">
            <span className="eyebrow">THE EVENING, UNFOLDING</span>
            <h2>Every hour<br />has its <em>magic.</em></h2>
            <p>A thoughtfully composed celebration, from golden hour to the first light of a brand-new year.</p>
            <span className="programme-ornament" aria-hidden="true">✳</span>
          </div>
          <div className="timeline">
            <article className="timeline-item">
              <span className="timeline-time">7:00 <small>PM</small></span>
              <div><h3>The welcome</h3><p>Step into the evening with a sparkling reception and a first toast to what’s ahead.</p></div>
              <span className="timeline-symbol">✧</span>
            </article>
            <article className="timeline-item">
              <span className="timeline-time">8:30 <small>PM</small></span>
              <div><h3>Supper &amp; sound</h3><p>A celebratory feast, live performances and a dance floor that never stands still.</p></div>
              <span className="timeline-symbol">✦</span>
            </article>
            <article className="timeline-item">
              <span className="timeline-time">11:45 <small>PM</small></span>
              <div><h3>The final countdown</h3><p>Come together beneath the night sky for the most anticipated moment of all.</p></div>
              <span className="timeline-symbol">✧</span>
            </article>
            <article className="timeline-item">
              <span className="timeline-time">12:00 <small>AM</small></span>
              <div><h3>Hello, 2027</h3><p>Midnight fireworks, the first song of the year, and a city celebrating as one.</p></div>
              <span className="timeline-symbol">✳</span>
            </article>
          </div>
        </div>
      </section>

      <section className="venue section-shell" id="venue">
        <div className="venue-copy">
          <span className="eyebrow eyebrow-dark">THE PLACE TO BE</span>
          <h2>Meet us where<br />the city <em>shines.</em></h2>
          <p className="lead">The Grand Hall<br />at the heart of it all.</p>
          <p>One extraordinary night deserves an extraordinary setting. Join us in a landmark transformed for one unforgettable New Year’s Eve.</p>
          <a className="inline-link" href="#invitation">Plan your evening <span>↗</span></a>
        </div>
        <div className="venue-card">
          <div className="venue-stars" aria-hidden="true">✦ · ✧ · ✳<br /><br />✧ · ✦</div>
          <div className="venue-building" aria-hidden="true">
            <div className="building-roof" />
            <div className="building-top"><i /><i /><i /><i /><i /></div>
            <div className="building-columns"><i /><i /><i /><i /><i /><i /><i /></div>
            <div className="building-base" />
          </div>
          <div className="venue-card-footer"><span>THE GRAND HALL</span><span>AN EVENING ABOVE THE ORDINARY</span></div>
        </div>
      </section>

      <section className="invitation" id="invitation">
        <div className="invitation-spark invitation-spark-left" aria-hidden="true">✳</div>
        <span className="eyebrow">THE YEAR AWAITS</span>
        <h2>Make this midnight<br /><em>matter.</em></h2>
        <p>Be there when the next chapter begins.</p>
        <form className="rsvp-form" onSubmit={handleRsvpSubmit}>
          <div className="rsvp-field">
            <label htmlFor="rsvp-name">Your name</label>
            <input id="rsvp-name" name="fullName" autoComplete="name" minLength={2} maxLength={100} required />
          </div>
          <div className="rsvp-field">
            <label htmlFor="rsvp-email">Email address</label>
            <input id="rsvp-email" name="email" type="email" autoComplete="email" maxLength={254} required />
          </div>
          <div className="rsvp-field">
            <label htmlFor="rsvp-guests">Party size</label>
            <select id="rsvp-guests" name="guestCount" defaultValue="1">
              {[1, 2, 3, 4, 5, 6, 7, 8].map((count) => (
                <option key={count} value={count}>{count}</option>
              ))}
            </select>
          </div>
          <button className="button button-light" type="submit" disabled={rsvpStatus === 'submitting'}>
            {rsvpStatus === 'submitting' ? 'Reserving...' : 'Reserve your place'} <span>↗</span>
          </button>
        </form>
        <p className={`rsvp-message rsvp-message-${rsvpStatus}`} id="rsvp-message" role="status" aria-live="polite">
          {rsvpMessage}
        </p>
        <div className="invitation-spark invitation-spark-right" aria-hidden="true">✦</div>
      </section>

      <footer className="site-footer">
        <a className="wordmark footer-wordmark" href="#home">
          <span className="wordmark-mark" aria-hidden="true">✳</span>
          <span>THE GRAND HOUR<small>NEW YEAR’S EVE · 2026</small></span>
        </a>
        <p>Here’s to everything that comes next.</p>
        <a className="back-top" href="#home">BACK TO THE TOP ↑</a>
      </footer>
    </main>
  )
}

export default App
