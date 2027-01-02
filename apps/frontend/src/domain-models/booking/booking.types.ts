export type SeatBookingResponse = {
  seatId: string;
  ticketCategory: string;
  pricePaid: number;
  status: string;
};

export type BookingResponse = {
  bookingId: string;
  bookingReference: string;
  customerId: string;
  showtimeId: string;
  status: string;
  totalAmount: number;
  expiresAt: string | null;
  createdAt: string;
  seats: SeatBookingResponse[];
};

/**
 * PUT request for a booking header; seat bookings are not changed. Omitted
 * totalAmount defaults to 0 and omitted expiresAt clears the existing value.
 * There is no generic booking POST endpoint.
 */
export type BookingRequest = {
  bookingReference: string;
  customerId: string;
  showtimeId: string;
  status: string;
  totalAmount?: number;
  expiresAt?: string | null;
};

/** Customer and showtime identifiers may be repeated in the query string. */
export type BookingFilter = {
  customerIds?: string[] | null;
  showtimeIds?: string[] | null;
  status?: string | null;
  bookingReference?: string | null;
};
