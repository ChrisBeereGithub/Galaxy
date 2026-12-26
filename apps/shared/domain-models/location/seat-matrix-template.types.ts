import type { NullablePatch } from '@/shared/global-types/patch.types';

export type SeatMatrixTemplateModel = {
  templateId: string;
  name: string;
  templateJson: string;
  updatedAt: string;
};

export type SeatMatrixTemplateResponse = SeatMatrixTemplateModel;
export type SeatMatrixTemplateRequest = Pick<SeatMatrixTemplateModel, 'name' | 'templateJson'>;
export type SeatMatrixTemplatePatch = NullablePatch<SeatMatrixTemplateRequest>;
