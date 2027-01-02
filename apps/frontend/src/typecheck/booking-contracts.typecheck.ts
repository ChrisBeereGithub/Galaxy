import type { BookingFilter, BookingRequest, BookingResponse, SeatBookingResponse } from '@/domain-models/booking/booking.types';
import type { CheckoutReadiness, CheckoutResult, SimulatedCheckoutRequest } from '@/domain-models/booking/checkout.types';
import type { ReservationRequest, ReservationResponse, ReservationSeatRequest, ReservationSeatResponse } from '@/domain-models/booking/reservation.types';
import type { PagedResult } from '@/shared/paged-result.types';

type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Assert<T extends true> = T;

export type BookingContractShapeChecks = [
  Assert<Equal<BookingRequest, { bookingReference: string; customerId: string; showtimeId: string; status: string; totalAmount?: number; expiresAt?: string | null }>>,
  Assert<Equal<BookingResponse, { bookingId: string; bookingReference: string; customerId: string; showtimeId: string; status: string; totalAmount: number; expiresAt: string | null; createdAt: string; seats: SeatBookingResponse[] }>>,
  Assert<Equal<SeatBookingResponse, { seatId: string; ticketCategory: string; pricePaid: number; status: string }>>,
  Assert<Equal<BookingFilter, { customerIds?: string[] | null; showtimeIds?: string[] | null; status?: string | null; bookingReference?: string | null }>>,
  Assert<Equal<ReservationRequest, { customerId: string; showtimeId: string; seats: ReservationSeatRequest[] }>>,
  Assert<Equal<ReservationSeatRequest, { seatId: string; ticketCategory: string; price: number }>>,
  Assert<Equal<ReservationSeatResponse, { seatId: string; ticketCategory: string; price: number; status: string }>>,
  Assert<Equal<ReservationResponse, { bookingId: string; bookingReference: string; customerId: string; showtimeId: string; status: string; totalAmount: number; expiresAt: string; createdAt: string; seats: ReservationSeatResponse[] }>>,
  Assert<Equal<SimulatedCheckoutRequest, { outcome?: 'success' | 'authorization_declined' }>>,
  Assert<Equal<CheckoutResult, { bookingId: string; status: string; amount: number; currency: string }>>,
  Assert<Equal<CheckoutReadiness, { bookingId: string; status: string; readyToCapture: boolean; expiresAt: string | null }>>,
];

const booking: BookingRequest = { bookingReference: 'REFERENCE', customerId: 'id', showtimeId: 'id', status: 'RESERVED' };
const bookingFilter: BookingFilter = { customerIds: ['id'], showtimeIds: null };
const page: PagedResult<BookingResponse> = { items: [], page: 1, pageSize: 10, totalCount: 0 };
const reservation: ReservationRequest = { customerId: 'id', showtimeId: 'id', seats: [{ seatId: 'A1', ticketCategory: 'adult', price: 10 }] };
const checkout: SimulatedCheckoutRequest = {};
const declinedCheckout: SimulatedCheckoutRequest = { outcome: 'authorization_declined' };

// @ts-expect-error Booking references are required for replacement.
const invalidBooking: BookingRequest = { customerId: 'id', showtimeId: 'id', status: 'RESERVED' };
// @ts-expect-error Booking seats are read-only through the booking header.
const invalidBookingSeats: BookingRequest = { ...booking, seats: [] };
// @ts-expect-error Reservation seats require a price.
const invalidSeat: ReservationSeatRequest = { seatId: 'A1', ticketCategory: 'adult' };
// @ts-expect-error Null seats do not pass reservation validation.
const invalidReservation: ReservationRequest = { ...reservation, seats: [null] };
// @ts-expect-error Only supported checkout outcomes are accepted.
const invalidCheckout: SimulatedCheckoutRequest = { outcome: 'failure' };
// @ts-expect-error Expiry is present even when no expiration is set.
const invalidReadiness: CheckoutReadiness = { bookingId: 'id', status: 'AUTHORIZED', readyToCapture: true };

export { booking, bookingFilter, page, reservation, checkout, declinedCheckout, invalidBooking, invalidBookingSeats, invalidSeat, invalidReservation, invalidCheckout, invalidReadiness };
