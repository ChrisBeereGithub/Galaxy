import { JSX } from "react";
import { useState } from "react";
import { Button } from "@/components/button/Button";

export type Navlink = [string, string];

export type NavbarDropdownProps = {
  links: Navlink[];
  title: string;
  align?: "left" | "right";
};

export function NavbarDropdown({
  links,
  title,
  align = "left",
}: NavbarDropdownProps): JSX.Element {
  const [isOpen, setIsOpen] = useState(false);

  return (
    // Relative wrapper keeps the button locked in navbar flow
    <div
      className="relative inline-flex h-full items-center"
      onMouseEnter={() => setIsOpen(true)}
      onMouseLeave={() => setIsOpen(false)}
    >
      {/* Button stays fixed inside the navbar */}
      <Button
        type="button"
        variant="icon"
        aria-expanded={isOpen}
        onClick={() => setIsOpen((prev) => !prev)}
        className="gap-1.5 text-[14px] transition-colors focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-accent-pink"
      >
        <span>{title}</span>
      </Button>
      {/* Floating menu: absolute + z-50 keeps it above the navbar and page */}
      {isOpen && (
        <div
          className={`absolute top-full z-50 w-48 pt-2 ${
            align === "right" ? "right-0" : "left-0"
          }`}
        >
          <ul className="list-none rounded-md border border-outline-subtle bg-surface-secondary py-1 shadow-xl">
            {links.map(([name, url]) => (
              <li key={url} className="m-0 list-none">
                <a
                  href={url}
                  className="block whitespace-nowrap px-4 py-2.5 text-[13px] text-content-secondary transition-colors hover:bg-surface-interactive hover:text-accent-green focus-visible:bg-surface-interactive focus-visible:text-accent-green focus-visible:outline-none"
                >
                  {name}
                </a>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}
