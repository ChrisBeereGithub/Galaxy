import { defineQuery } from "next-sanity";

export const HOME_PAGE_QUERY = defineQuery(`
  *[_id == "homePage" && _type == "homePage"][0]{
    title,
    heading,
    intro,
    mainImage
  }
`);

export const FOOTER_QUERY = defineQuery(`
  *[_id == "footer" && _type == "footer"][0]{ text }
`);
