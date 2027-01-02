export type SeatMatrixTemplateResponse = {
  templateId: string;
  name: string;
  templateJson: string;
  updatedAt: string;
};

export type SeatMatrixTemplateRequest = {
  name: string;
  templateJson: string;
};
