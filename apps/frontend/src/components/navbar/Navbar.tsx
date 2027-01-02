import type { JSX } from 'react';
import { Button } from '@/components/button/Button';
import { LocationIcon, LogoIcon, SearchIcon } from './NavbarIcons';
import { NavbarDropdown, type Navlink } from '@/components/navbar/NavbarDropdown';

const links: Navlink[]=[
  ['Cinemas','cinemas-admin'],
  ['Films','films-admin'],
  ['Locations','locations-admin'],
  ['Screens','screens-admin'],
  ['Showtimes', 'showtimes-admin']
];

export function Navbar(): JSX.Element {
  return (
    <header className="sticky top-0 z-50 border-0 border-b border-solid border-b-outline-subtle/45 bg-surface-secondary/92">
      <div className="mx-auto max-w-[1280px] px-6 flex h-16 items-center justify-between [@media(width>=1440px)]:h-14 [@media(1024px<width<1440px)]:h-auto [@media(1024px<width<1440px)]:flex-wrap [@media(1024px<width<1440px)]:gap-y-1 [@media(1024px<width<1440px)]:py-1">
        <a href="/" className="flex items-center gap-2.5 text-[16px] font-bold tracking-[0.06em]">
          <LogoIcon />
          <span>SCREEN STAR</span>
        </a>
        <nav className="flex items-center gap-7 text-[14px] text-content-secondary [&_a:hover]:text-content-primary [@media(width<=640px)]:hidden [@media(1024px<width<1440px)]:order-last [@media(1024px<width<1440px)]:w-full [@media(1024px<width<1440px)]:justify-center">
          <a href="/" className="text-content-primary">Films</a>
          <a href="/">Cinemas</a>
          <a href="/">Food &amp; Drinks</a>
          <a href="/">Screen Club</a>
          <a href="/">Offers</a>
          <NavbarDropdown links={links} title='Admin'/>
        </nav>
        <div className="flex items-center gap-3">
          <Button variant="icon" aria-label="Search">
            <SearchIcon />
          </Button>
          <Button variant="filter">
            <LocationIcon />
            <span>London &bull; IMAX</span>
          </Button>
          <Button variant="signIn">Sign In</Button>
        </div>
      </div>
    </header>
  );
}
