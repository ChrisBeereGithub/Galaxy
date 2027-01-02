import type { ComponentPropsWithRef, JSX } from 'react';

const interactive =
  'inline-flex items-center justify-center border border-solid border-outline-subtle bg-surface-interactive text-content-primary transition-all duration-200 ease-[ease] hover:border-accent-green hover:text-accent-green active:scale-[0.96]';
const cinemaButton = `${interactive} gap-2 rounded-[6px] hover:shadow-[0_0_15px_rgba(34,197,94,0.35)]`;
const cinemaPill = `${interactive} gap-1.5 rounded-full text-[12px] font-medium hover:shadow-[0_0_12px_rgba(34,197,94,0.3)]`;

const variants = {
  hero: `${cinemaButton} px-5 py-2.5 text-[14px] font-semibold`,
  quickBook: `${cinemaButton} px-2.5 py-1 text-[11px] font-medium`,
  join: `${cinemaButton} px-5 py-[9px] text-[13px] font-medium`,
  signIn: `${cinemaButton} px-4 py-1.5 text-[13px] font-medium`,
  filter: `${cinemaPill} px-[14px] py-[5px]`,
  time: `${cinemaPill} w-full px-0 py-1`,
  icon: 'inline-flex items-center border-0 bg-transparent p-1.5 text-content-secondary hover:text-content-primary',
};

type ButtonProps = ComponentPropsWithRef<'button'> & {
  variant: keyof typeof variants;
};

export function Button({ variant, className, ...props }: ButtonProps): JSX.Element {
  return <button className={className ? `${variants[variant]} ${className}` : variants[variant]} {...props} />;
}
