import type { CinemaResponse } from '@/shared/domain-models/location/cinema.types';
import type { HTTP_STATUS } from '@/bff/app/lib/constants';

export type AliasCheck = [CinemaResponse, typeof HTTP_STATUS];
