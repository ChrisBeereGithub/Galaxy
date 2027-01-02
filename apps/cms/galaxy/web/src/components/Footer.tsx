import { sanityFetch } from "@/sanity/live";
import { FOOTER_QUERY } from "@/sanity/queries";

export async function Footer() {
  "use cache";

  const { data: footer } = await sanityFetch({ query: FOOTER_QUERY });

  if (!footer?.text) {
    return null;
  }

  return (
    <footer className="border-t border-zinc-200 px-6 py-6 dark:border-zinc-800">
      <p className="mx-auto max-w-4xl whitespace-pre-line text-sm text-zinc-600 dark:text-zinc-400">
        {footer.text}
      </p>
    </footer>
  );
}
