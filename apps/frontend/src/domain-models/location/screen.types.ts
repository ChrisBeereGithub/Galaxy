export type ScreenResponse = {
  screenId: string;
  cinemaId: string;
  name: string;
  totalCapacity: number;
  layoutVersion: number;
  seatMatrixJson: string;
  updatedAt: string;
};

/**
 * POST and PUT request: cinemaId, name and seatMatrixJson are required.
 * Omitted totalCapacity and layoutVersion default to 0 and 1, including on
 * PUT (they do not retain their existing values).
 * The server generates screenId and sets updatedAt on creation and updates.
 */
export type ScreenRequest = {
  cinemaId: string;
  name: string;
  totalCapacity?: number;
  layoutVersion?: number;
  seatMatrixJson: string;
};

export type ScreenFilter = {
  cinemaIds?: string[] | null;
};
