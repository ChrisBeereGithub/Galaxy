import type { JSX } from 'react';
import { FilmHero } from '@/components/film/FilmHero';
import { FilmCarousel } from '@/components/film/FilmCarousel';

export function FilmsPage(): JSX.Element {
  return (
    <main>
      <FilmHero />
      <FilmCarousel />
    </main>
  );
}