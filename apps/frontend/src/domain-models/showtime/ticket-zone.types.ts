export type TicketZoneResponse = {
  ticketZoneId: string;
  name: string;
  displayOrder: number;
  isActive: boolean;
  createdAt: string;
};

/**
 * POST request: displayOrder and isActive default to 0 and true when omitted.
 * The server generates ticketZoneId and createdAt when creating a ticket zone.
 */
export type TicketZoneCreateRequest = {
  name: string;
  displayOrder?: number;
  isActive?: boolean;
};

/** PUT request: omitted displayOrder and isActive default to 0 and true. */
export type TicketZoneRequest = {
  name: string;
  displayOrder?: number;
  isActive?: boolean;
};

export type TicketZoneFilter = {
  isActive?: boolean | null;
};
