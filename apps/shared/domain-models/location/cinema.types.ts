import type { NullablePatch } from '@/shared/global-types/patch.types';

export type CinemaModel = {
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

export type CinemaResponse = CinemaModel;

export type CreateCinemaRequest = Pick<CinemaModel, 'locationId' | 'name' | 'latitude' | 'longitude'>
  & Partial<Pick<CinemaModel, 'addressLine1' | 'postcode' | 'externalPlaceId'>>;

export type CinemaPatch = NullablePatch<CreateCinemaRequest>;

export type CinemaFilter = {
  locationIds?: Array<CinemaModel['locationId']> | null;
};