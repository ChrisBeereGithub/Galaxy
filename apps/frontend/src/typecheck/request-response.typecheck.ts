import type { CinemaFilter, CinemaResponse, CinemaRequest } from '@/domain-models/location/cinema.types';
import type { LocationFilter, LocationRequest, LocationResponse } from '@/domain-models/location/location.types';
import type { ScreenFilter, ScreenRequest, ScreenResponse } from '@/domain-models/location/screen.types';
import type { SeatMatrixTemplateRequest, SeatMatrixTemplateResponse } from '@/domain-models/location/seat-matrix-template.types';

type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Assert<T extends true> = T;

export type ContractShapeChecks = [
  Assert<Equal<LocationRequest, { name: string; region?: string | null; countryCode?: string; timeZoneId?: string }>>,
  Assert<Equal<LocationResponse, { locationId: string; name: string; region: string | null; countryCode: string; timeZoneId: string; createdAt: string }>>,
  Assert<Equal<CinemaRequest, { locationId: string; name: string; addressLine1?: string | null; postcode?: string | null; latitude: number; longitude: number; externalPlaceId?: string | null }>>,
  Assert<Equal<CinemaResponse, { cinemaId: string; locationId: string; name: string; addressLine1: string | null; postcode: string | null; latitude: number; longitude: number; externalPlaceId: string | null; createdAt: string }>>,
  Assert<Equal<ScreenRequest, { cinemaId: string; name: string; totalCapacity?: number; layoutVersion?: number; seatMatrixJson: string }>>,
  Assert<Equal<ScreenResponse, { screenId: string; cinemaId: string; name: string; totalCapacity: number; layoutVersion: number; seatMatrixJson: string; updatedAt: string }>>,
  Assert<Equal<SeatMatrixTemplateRequest, { name: string; templateJson: string }>>,
  Assert<Equal<SeatMatrixTemplateResponse, { templateId: string; name: string; templateJson: string; updatedAt: string }>>,
  Assert<Equal<LocationFilter, { countryCode?: string | null; page?: number; pageSize?: number }>>,
  Assert<Equal<CinemaFilter, { locationIds?: string[] | null; page?: number; pageSize?: number }>>,
  Assert<Equal<ScreenFilter, { cinemaIds?: string[] | null }>>,
];

// @ts-expect-error Location names are required.
const invalidLocation: LocationRequest = {};
// @ts-expect-error Server-managed fields cannot be supplied in a request.
const invalidLocationCreatedAt: LocationRequest = { name: 'London', createdAt: null };
// @ts-expect-error Coordinates are numeric.
const invalidCinema: CinemaRequest = { locationId: 'id', name: 'Cinema', latitude: '51', longitude: 0 };
// @ts-expect-error Screen JSON is required.
const invalidScreen: ScreenRequest = { cinemaId: 'id', name: 'Screen' };
// @ts-expect-error Template JSON is required.
const invalidTemplate: SeatMatrixTemplateRequest = { name: 'Template' };

export { invalidLocation, invalidLocationCreatedAt, invalidCinema, invalidScreen, invalidTemplate };
