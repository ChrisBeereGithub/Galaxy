import { createClient } from "next-sanity";

export const client = createClient({
  projectId: "ofgxlp7n",
  dataset: "production",
  apiVersion: "2026-12-23",
  perspective: "published",
  useCdn: true,
});
