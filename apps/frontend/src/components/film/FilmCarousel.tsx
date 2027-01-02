import type { JSX } from 'react';
import { Button } from '@/components/button/Button';

const movies = [
  { title: "STORM'S EDGE", rating: '8.9', genre: 'Action Thriller', artwork: 'bg-[linear-gradient(135deg,#0f172a_0%,#1e3a5f_50%,#334155_100%)]', times: ['14:15', '17:30', '20:15'] },
  { title: 'NEON NIGHTS', rating: '9.1', genre: 'Cyberpunk Drama', artwork: 'bg-[linear-gradient(135deg,#1f1135_0%,#581c87_50%,#be185d_100%)]', times: ['15:00', '18:45', '21:30'] },
  { title: 'THE FORGOTTEN ORBIT', rating: '8.6', genre: 'Sci-Fi', artwork: 'bg-[linear-gradient(135deg,#0c192c_0%,#1d4ed8_55%,#0f172a_100%)]', times: ['13:20', '16:20', '18:50'] },
  { title: 'ECHOES OF TOMORROW', rating: '8.8', genre: 'Mystery', artwork: 'bg-[linear-gradient(135deg,#18181b_0%,#3f3f46_50%,#7f1d1d_100%)]', times: ['18:00', '19:15', '22:00'] },
];

export function FilmCarousel(): JSX.Element {
  return (
    <div>
      <section className={`mx-auto max-w-[1280px] px-6 pt-10 pb-16 [@media(width>1024px)]:pt-6`}>
        <div className="mb-7 flex flex-wrap items-center justify-between gap-4 [@media(width>1024px)]:mb-4">
          <h2 className="flex items-center gap-2.5 text-[18px] font-bold tracking-[0.04em] uppercase">
            <span className="inline-block size-2.5 rounded-full bg-(--accent-pink)"></span>
            <span>Now Showing</span>
          </h2>

          <div className="flex flex-wrap items-center gap-2">
            {['All', 'IMAX', 'Sci-Fi', 'Action', 'Thriller', 'Horror', 'Animation'].map((filter): JSX.Element => (
              <Button key={filter} variant="filter">{filter}</Button>
            ))}
          </div>
        </div>

        <div className="grid grid-cols-[repeat(4,1fr)] gap-5 [@media(640px<width<=1536px)]:grid-cols-[repeat(2,1fr)] [@media(width<=640px)]:grid-cols-[1fr]">
          {movies.map((movie): JSX.Element => (
            <article key={movie.title} className="flex flex-col justify-between rounded-xl border border-solid border-[rgba(62,62,70,0.5)] bg-(--bg-secondary) p-3.5">
              <div>
                <div className={`relative flex w-full items-end justify-end overflow-hidden rounded-lg p-2.5 h-[156px] ${movie.artwork}`}>
                  <Button variant="quickBook">Quick Book</Button>
                </div>
                <div className="mt-3 flex items-center justify-between">
                  <h3 className="text-[14px] font-bold tracking-[0.03em]">{movie.title}</h3>
                  <span className="text-[12px] font-bold text-(--accent-pink)">&#9733; {movie.rating}</span>
                </div>
                <p className="mt-0.5 mb-3.5 text-[12px] text-(--text-secondary)">{movie.genre}</p>
              </div>
              <div className="grid grid-cols-[repeat(3,1fr)] gap-1.5">
                {movie.times.map((time): JSX.Element => <Button key={time} variant="time">{time}</Button>)}
              </div>
            </article>
          ))}
        </div>

        <section className="mt-8 flex flex-wrap items-center justify-between gap-4 rounded-xl border border-solid border-[rgba(62,62,70,0.5)] bg-(--bg-secondary) px-6 py-5">
          <div>
            <h2 className="text-[16px] font-bold tracking-[0.03em] uppercase">Join Screen Star Club</h2>
            <p className="mt-1 text-[12px] font-medium text-(--accent-pink)">Free Popcorn &nbsp;&bull;&nbsp; 20% Off Tickets &nbsp;&bull;&nbsp; Exclusive Premieres</p>
          </div>
          <Button variant="join">Join Now</Button>
        </section>
      </section>
    </div>
  );
}
