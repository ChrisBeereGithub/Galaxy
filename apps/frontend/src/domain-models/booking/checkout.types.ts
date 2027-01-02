/** Development-only checkout authorization request; omitted outcome defaults to 'success'. */
export type SimulatedCheckoutRequest = {
  outcome?: 'success' | 'authorization_declined';
};

/** Returned by checkout authorization, status and capture-confirmation endpoints. */
export type CheckoutResult = {
  bookingId: string;
  status: string;
  amount: number;
  currency: string;
};

/** Readiness is a point-in-time result and does not guarantee a later capture will succeed. */
export type CheckoutReadiness = {
  bookingId: string;
  status: string;
  readyToCapture: boolean;
  expiresAt: string | null;
};
