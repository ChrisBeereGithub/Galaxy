import type { CinemaFilter, CinemaModel, CinemaPatch, CinemaResponse, CreateCinemaRequest } from '@/shared/domain-models/location/cinema.types';
import type { LocationFilter, LocationPatch, LocationRequest, LocationResponse } from '@/shared/domain-models/location/location.types';
import type { LocationSchemaResponse } from '@/shared/domain-models/location/location-schema.types';
import type { ScreenFilter, ScreenPatch, ScreenRequest, ScreenResponse } from '@/shared/domain-models/location/screen.types';
import type { SeatMatrixTemplatePatch, SeatMatrixTemplateRequest, SeatMatrixTemplateResponse } from '@/shared/domain-models/location/seat-matrix-template.types';
import type { PagedResult } from '@/shared/global-types/paged-result.types';

const create: CreateCinemaRequest = { locationId: 'id', name: 'Cinema', latitude: 51, longitude: 0 };
const patch: CinemaPatch = { name: null, latitude: 52 };
const location: LocationRequest = { name: 'Location' };
const locationPatch: LocationPatch = { countryCode: null };
const screen: ScreenRequest = { cinemaId: 'id', name: 'Screen', seatMatrixJson: '{}' };
const screenPatch: ScreenPatch = { totalCapacity: null };
const template: SeatMatrixTemplateRequest = { name: 'Template', templateJson: '{}' };
const templatePatch: SeatMatrixTemplatePatch = { templateJson: null };
const filters: [CinemaFilter, LocationFilter, ScreenFilter] = [{ locationIds: ['id'] }, { countryCode: null }, { cinemaIds: null }];
const page: PagedResult<CinemaResponse> = { items: [], page: 1, pageSize: 10, totalCount: 0 };
declare const cinema: CinemaModel;
declare const schema: LocationSchemaResponse;
const name: string = cinema.name;
const address: string | null = cinema.addressLine1;
const timestamp: string = cinema.createdAt;
const cinemas: CinemaResponse[] = schema.cinemas;
const locations: LocationResponse[] = schema.locations;
const screens: ScreenResponse[] = schema.screens;
const templates: SeatMatrixTemplateResponse[] = schema.seatMatrixTemplates;

// @ts-expect-error The current API assigns cinemaId; it is not a request field.
const invalidCreate: CreateCinemaRequest = { ...create, cinemaId: 'id' };
// @ts-expect-error The API response always contains createdAt.
const invalidResponse: CinemaResponse = { cinemaId: 'id', locationId: 'id', name: 'Cinema', addressLine1: null, postcode: null, latitude: 0, longitude: 0, externalPlaceId: null };
// @ts-expect-error Address can be null in API responses.
const nonNullableAddress: string = cinema.addressLine1;
// @ts-expect-error JSON timestamps are strings, not Date objects.
const date: Date = cinema.createdAt;
// @ts-expect-error Template JSON is required when creating a template.
const invalidTemplate: SeatMatrixTemplateRequest = { name: 'Template' };
// @ts-expect-error Screen capacity is numeric.
const invalidScreen: ScreenRequest = { ...screen, totalCapacity: '100' };
// @ts-expect-error Creation timestamps cannot be patched.
const invalidPatch: LocationPatch = { createdAt: null };

export { create, patch, location, locationPatch, screen, screenPatch, template, templatePatch, filters, page, name, address, timestamp, cinemas, locations, screens, templates, invalidCreate, invalidResponse, nonNullableAddress, date, invalidTemplate, invalidScreen, invalidPatch };
