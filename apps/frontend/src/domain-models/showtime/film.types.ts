export type FilmResponse = {
  filmId: string;
  title: string;
  synopsis: string | null;
  runtimeMinutes: number;
  ageRating: string;
  releaseDate: string | null;
  posterUrl: string | null;
  isActive: boolean;
  createdAt: string;
};

/**
 * POST and PUT request: releaseDate is a date-only string (YYYY-MM-DD).
 * synopsis, releaseDate and posterUrl may be omitted or null; on PUT, omitting
 * them clears their existing values. isActive defaults to true, including on PUT.
 * The server generates filmId and createdAt when creating a film.
 */
export type FilmRequest = {
  title: string;
  synopsis?: string | null;
  runtimeMinutes: number;
  ageRating: string;
  releaseDate?: string | null;
  posterUrl?: string | null;
  isActive?: boolean;
};

export type FilmFilter = {
  isActive?: boolean | null;
};
