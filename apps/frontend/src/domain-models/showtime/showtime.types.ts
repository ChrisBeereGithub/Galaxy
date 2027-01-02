export type ZonePriceResponse = {
  ticketZoneId: string;
  ticketCategory: string;
  price: number;
};

export type ShowtimeResponse = {
  showtimeId: string;
  screenId: string;
  filmId: string;
  startTimeUtc: string;
  endTimeUtc: string;
  format: string;
  audioLanguage: string;
  hasSubtitles: boolean;
  hasAudioDescription: boolean;
  status: string;
  createdAt: string;
  pricing: ZonePriceResponse[];
};

/**
 * POST and PUT request: omitted format, audioLanguage, hasSubtitles,
 * hasAudioDescription and status default to '2D', 'EN', false, false and
 * 'SCHEDULED', including on PUT. Pricing is read-only through the showtime.
 * The server generates showtimeId and createdAt when creating a showtime.
 */
export type ShowtimeRequest = {
  screenId: string;
  filmId: string;
  startTimeUtc: string;
  endTimeUtc: string;
  format?: string;
  audioLanguage?: string;
  hasSubtitles?: boolean;
  hasAudioDescription?: boolean;
  status?: string;
};

/** Start-time range: startTimeFromUtc is inclusive and startTimeToUtc is exclusive. */
export type ShowtimeFilter = {
  filmIds?: string[] | null;
  screenIds?: string[] | null;
  status?: string | null;
  startTimeFromUtc?: string | null;
  startTimeToUtc?: string | null;
};
