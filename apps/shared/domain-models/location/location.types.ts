import type { NullablePatch } from '@/shared/global-types/patch.types';

export type LocationModel = {
	locationId: string;
	name: string;
	region: string | null;
	countryCode: string;
	timeZoneId: string;
	createdAt: string;
};

export type LocationResponse = LocationModel;

export type LocationRequest = Pick<LocationModel, 'name'>
	& Partial<Pick<LocationModel, 'region' | 'countryCode' | 'timeZoneId'>>;

export type LocationPatch = NullablePatch<LocationRequest>;

export type LocationFilter = {
	countryCode?: LocationModel['countryCode'] | null;
};