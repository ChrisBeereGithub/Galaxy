export type CinemaResponse = {
  cinemaId: string;
  locationId: string;
  name: string;
  addressLine1: string | null;
  postcode: string | null;
  latitude: number;
  longitude: number;
  externalPlaceId: string | null;
  createdAt: string;
};

/**
 * POST and PUT request: locationId, name, latitude and longitude are required.
 * addressLine1, postcode and externalPlaceId may be omitted or null; on PUT,
 * omitting them clears their existing values.
 * The server generates cinemaId and createdAt when creating a cinema.
 */
export type CinemaRequest = {
  locationId: string;
  name: string;
  addressLine1?: string | null;
  postcode?: string | null;
  latitude: number;
  longitude: number;
  externalPlaceId?: string | null;
};

/** Body for POST /v1/cinemas/search; omitted, null or empty locationIds do not filter. Pagination defaults to page 1, pageSize 50. */
export type CinemaFilter = {
  locationIds?: string[] | null;
  page?: number;
  pageSize?: number;
};