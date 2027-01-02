import type { JSX } from 'react';
import { Button } from '@/components/button/Button';
import '@/components/film/FilmHero.css';

export function FilmHero(): JSX.Element {
  return (
    <div>
      <section className="relative overflow-hidden border-0 border-b border-solid border-b-outline-subtle/45 bg-surface-primary py-[76px] [@media(width>1024px)]:py-6">
        <div className="film-hero-artwork absolute inset-y-0 right-0 z-[1] w-[68%] bg-[#16222f] bg-cover bg-center [@media(width<=1536px)]:w-full" role="img" aria-label="Chrono Drift hero artwork"></div>
        <div className="film-hero-fade pointer-events-none absolute inset-0 z-[2]"></div>

        <div className="mx-auto max-w-[1280px] px-6 relative z-[3] flex items-center justify-between gap-8">
          <div className="max-w-[560px]">
            <h1 className="text-[44px] leading-[1.1] font-extrabold tracking-[-0.01em] uppercase [@media(width<=640px)]:text-[32px]">Chrono Drift:<br />The Last Horizon</h1>

            <div className="mt-4 flex flex-wrap items-center gap-3 text-[12px] font-semibold text-content-secondary">
              <span className="font-bold text-accent-pink">&#9733; 9.4</span>
              <span className="text-outline-subtle">|</span>
              <span>IMAX 3D</span>
              <span className="text-outline-subtle">|</span>
              <span>ACTION / SCI-FI</span>
              <span className="text-outline-subtle">|</span>
              <span>2H 18M</span>
            </div>

            <p className="mt-4 max-w-[460px] text-[14px] text-[#d1d5db]">
              In the final epoch of time, a rogue crew undertakes the ultimate jump across dying galaxies.
            </p>

            <div className="mt-7 flex flex-wrap items-center gap-3.5">
              <Button variant="hero">
                <svg width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M15 5v2m0 4v2m0 4v2M5 5a2 2 0 00-2 2v3a2 2 0 110 4v3a2 2 0 002 2h14a2 2 0 002-2v-3a2 2 0 110-4V7a2 2 0 00-2-2H5z" />
                </svg>
                <span>Book Tickets</span>
              </Button>

              <Button variant="hero">
                <svg width="16" height="16" className="text-accent-pink" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" d="M5.25 5.653c0-.856.917-1.398 1.667-.986l11.54 6.348a1.125 1.125 0 010 1.971l-11.54 6.347a1.125 1.125 0 01-1.667-.985V5.653z" />
                </svg>
                <span>Watch Trailer</span>
              </Button>
            </div>
          </div>

          <aside className="w-[260px] shrink-0 rounded-xl border border-solid border-outline-subtle/65 bg-surface-secondary/88 p-4 backdrop-blur-[10px] [@media(width<=1536px)]:hidden">
            <div className="mb-2.5 flex justify-end">
              <a href="#" className="text-[12px] font-semibold text-accent-pink hover:underline">View All Films &rarr;</a>
            </div>
            <div className="relative flex w-full items-end justify-end overflow-hidden rounded-lg p-2.5 mb-3 h-24 bg-[linear-gradient(135deg,#1b2838_0%,#3a6073_55%,#0f172a_100%)]"></div>
            <div className="text-[13px] font-semibold">Ticket Booking</div>
            <div className="mb-3 text-[11px] text-content-secondary">Quick Selector</div>
            <div className="grid grid-cols-[repeat(3,1fr)] gap-1.5">
              <Button variant="time">14:15</Button>
              <Button variant="time">17:30</Button>
              <Button variant="time">20:15</Button>
            </div>
          </aside>
        </div>
      </section>
    </div>
  );
}