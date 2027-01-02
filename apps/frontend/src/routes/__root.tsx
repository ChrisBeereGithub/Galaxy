import { createRootRoute, Link, Outlet } from '@tanstack/react-router';
import { TanStackRouterDevtools } from '@tanstack/react-router-devtools';
import type { JSX } from 'react';
import { Navbar } from '@/components/navbar/Navbar';

const RootLayout = (): JSX.Element => (
  <>
    {/* Persistent global UI */}
    <Navbar />

    {/* Current page */}
    <Outlet />

    {/* Router DevTools (automatically stripped in production builds) */}
    {/* <TanStackRouterDevtools /> */}
  </>
);

export const Route = createRootRoute({ component: RootLayout });