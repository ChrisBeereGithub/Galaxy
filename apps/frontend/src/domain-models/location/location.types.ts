export type LocationResponse = {
	locationId: string;
	name: string;
	region: string | null;
	countryCode: string;
	timeZoneId: string;
	createdAt: string;
};

/**
 * POST and PUT request: name is required; region may be omitted or null.
 * Omitted countryCode and timeZoneId default to 'GB' and 'GMT Standard Time',
 * including on PUT (they do not retain their existing values).
 * The server generates locationId and createdAt when creating a location.
 */
export type LocationRequest = {
	name: string;
	region?: string | null;
	countryCode?: string;
	timeZoneId?: string;
};

/** Query parameters for GET /v1/locations. */
export type LocationFilter = {
	countryCode?: string | null;
	/** 1-100000; defaults to 1. */
	page?: number;
	/** 1-100; defaults to 50. */
	pageSize?: number;
};