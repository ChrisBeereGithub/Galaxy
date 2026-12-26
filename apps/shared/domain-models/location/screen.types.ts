import type { NullablePatch } from '@/shared/global-types/patch.types';

export type ScreenModel = {
  screenId: string;
  cinemaId: string;
  name: string;
  totalCapacity: number;
  layoutVersion: number;
  seatMatrixJson: string;
  updatedAt: string;
};

export type ScreenResponse = ScreenModel;

export type ScreenRequest = Pick<ScreenModel, 'cinemaId' | 'name' | 'seatMatrixJson'>
  & Partial<Pick<ScreenModel, 'totalCapacity' | 'layoutVersion'>>;

export type ScreenPatch = NullablePatch<ScreenRequest>;

export type ScreenFilter = {
  cinemaIds?: Array<ScreenModel['cinemaId']> | null;
};
