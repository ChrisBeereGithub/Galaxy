import { createImageUrlBuilder } from "@sanity/image-url";
import Image from "next/image";
import { Suspense } from "react";
import { client } from "@/sanity/client";
import { sanityFetch } from "@/sanity/live";
import { HOME_PAGE_QUERY } from "@/sanity/queries";

async function HomeContent() {
  "use cache";

  const { data: page } = await sanityFetch({ query: HOME_PAGE_QUERY });

  if (!page) {
    return <p>No home page has been published yet.</p>;
  }

  const image = page.mainImage;
  const imageUrl = image?.asset?._ref && image.alt
    ? createImageUrlBuilder(client).image(image).width(1200).height(675).fit("crop").url()
    : null;

  return (
    <>
      <h1 className="text-4xl font-semibold tracking-tight">{page.heading || page.title}</h1>
      {page.intro && <p className="whitespace-pre-line text-lg">{page.intro}</p>}
      {imageUrl && image?.alt && (
        <Image className="h-auto w-full rounded-lg" src={imageUrl} alt={image.alt} width={1200} height={675} priority />
      )}
    </>
  );
}

export default function Home() {
  return (
    <main className="mx-auto flex w-full max-w-4xl flex-1 flex-col gap-6 px-6 py-16">
      <Suspense fallback={<p>Loading home page...</p>}>
        <HomeContent />
      </Suspense>
    </main>
  );
}
