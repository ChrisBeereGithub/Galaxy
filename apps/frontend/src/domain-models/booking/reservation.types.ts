export type ReservationSeatRequest = {
  seatId: string;
  ticketCategory: string;
  price: number;
};

export type ReservationSeatResponse = {
  seatId: string;
  ticketCategory: string;
  price: number;
  status: string;
};

/**
 * Development-only POST /v1/reservations request. Provide 1 to 100 seats with
 * case-insensitively unique seat IDs; the API validates text and price limits.
 */
export type ReservationRequest = {
  customerId: string;
  showtimeId: string;
  seats: ReservationSeatRequest[];
};

/** The server generates bookingId and bookingReference for the reservation. */
export type ReservationResponse = {
  bookingId: string;
  bookingReference: string;
  customerId: string;
  showtimeId: string;
  status: string;
  totalAmount: number;
  expiresAt: string;
  createdAt: string;
  seats: ReservationSeatResponse[];
};
