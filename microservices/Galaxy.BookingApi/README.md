# Booking API components

All resource routes require the `/v1` prefix.

The development-only flow is **reserve seats -> authorize and queue checkout -> check fulfillment -> capture externally -> confirm capture and complete the queue message**.

## Reservation and checkout flow

1. **Reserve:** `POST /v1/reservations` creates a managed booking and holds the requested seats for five minutes. For example:

   ```json
   {"customerId":"2a88f814-86a7-42d2-9922-d8b9b80cb53a","showtimeId":"d721699f-194c-4c3b-a1ec-d2e5a89a0a13","seats":[{"seatId":"A1","ticketCategory":"ADULT","price":12.50}]}
   ```

   Customer and showtime IDs are GUIDs; seat IDs remain seat labels. The GUID cutover requires empty affected tables and a fresh Service Bus namespace. Apply all API migrations and restart the peer services before attempting captured-payment enrichment.

   A successful request returns 201 with the booking ID, reference and expiry; unavailable seats return 409. New reservation references have the format `BK-XXXX-XXXX`, with eight randomly generated Crockford Base32 characters (`0-9`, `A-H`, `J-K`, `M-N`, `P-T`, `V-Z`); uniqueness is enforced by the database and collisions are retried. They are identifiers, not access credentials. The service records the original seats and prices for later checks. It can reclaim expired managed holds; a background worker also expires old reservations and voids their simulated authorizations.

2. **Authorize and queue:** `POST /v1/bookings/{id}/checkout` with `{"outcome":"success"}` atomically records a simulated GBP authorization and a pending SQL outbox entry, then immediately attempts publication to the session-enabled `booking-checkout` Service Bus queue before returning 202 with `AUTHORIZED`. A concurrent publisher may claim the entry first. The send has a 30-second timeout, so a slow broker can delay the response. The message body and session ID identify the booking; the stable message ID identifies the payment. Repeated requests reuse the existing payment. Use `authorization_declined` to simulate a decline; a declined payment returns 200 and has no outbox entry. Invalid outcomes return 400, and an unavailable reservation returns 409. The former `capture_failed` outcome is not supported because capture is external.

   The publisher uses time-limited leases to coordinate instances, checks eligibility before sending, and retries broker failures in the background with exponential backoff without another checkout request. A restart can reclaim an expired lease. SQL and Service Bus operations are not atomic: an interrupted send or database commit can create duplicate messages with the same message ID. The hold can expire during a send, so publication does not guarantee readiness.

3. **Check fulfillment:** `GET /v1/bookings/{id}/checkout/readiness` returns `bookingId`, `status`, `readyToCapture` and `expiresAt`, or 404 if the checkout is missing. For example:

   ```json
   {"bookingId":"b88c9f49-b36c-4235-a9a5-39004dd491ca","status":"AUTHORIZED","readyToCapture":true,"expiresAt":"2026-01-01T12:05:00"}
   ```

   Readiness is true when the payment is authorized, queue publication is recorded, and the unexpired booking and seats still match the original reservation, including showtime, categories, prices and total. This request does not query the broker, change booking or payment state, or remove the message. It is a point-in-time check: expiry or another change can make the reservation unfulfillable before capture completes.

4. **Confirm capture:** After an external capture succeeds, `POST /v1/bookings/{id}/checkout/capture-confirmation` with no body records the simulated confirmation. It independently rechecks authorization, recorded publication and fulfillment; a prior readiness request is not required. If eligible, the payment becomes `CAPTURED` and the booking and seats become `CONFIRMED`. The API then completes messages in that booking's queue session. A missing reservation or payment returns 409.

   If confirmation is late, unexpected or the reservation cannot be fulfilled, the payment becomes `CAPTURE_REVIEW` for manual reconciliation, and the API does not complete its queue messages. Repeated confirmations return the recorded captured or review result. If queue completion fails, the API returns 503; capture may already be committed, so retry confirmation. If messages have disappeared or settlement succeeded but the SQL update failed, manual reconciliation may be required.

   Successful capture atomically records a booking draft in the payment-captured SQL outbox. After capture, a background publisher resolves customer, showtime, film, screen and cinema descriptions, persists the enriched event, and retries publication independently of queue completion. Missing descriptions leave the event pending. The Fulfilment API stores the event and runs simulated barcode and email steps; no barcode or email is actually produced. Existing captured payments are not backfilled. See the repository's [captured-payment fulfilment documentation](../../README.md#captured-payment-fulfilment-simulation) for configuration, GUID cutover, delivery and retry limitations.

`GET /v1/bookings/{id}/checkout` returns the current payment status, amount and GBP currency, or 404 if no payment exists. All reservation and checkout endpoints return 404 outside Development.

## Bookings

The `/v1/bookings` endpoints provide listing, retrieval, update and deletion operations. There is no generic booking creation endpoint; use the development-only reservation flow to create a managed booking.
The booking service prevents generic updates or deletion of reservations managed by the checkout flow, returning a conflict instead. 
Booking-specific service and contracts are colocated under `Bookings`; the service queries the shared database context directly. The context, entities and migrations remain under `Data`.
The reservation table rename migration preserves existing data in `booking.Reservations` and `booking.ReservationSeats`; it is applied at API startup.

## Limitations

Reservation and checkout are currently a **Development-only simulation**.
They accept caller-supplied seat IDs and prices, do not call a payment provider, and are not suitable for real payments or production reservations.
The API does not authenticate capture confirmations or verify provider events. No provider webhook is implemented; the API has no authentication and must not be exposed publicly.

The Service Bus emulator does not preserve messages across container restarts and limits their lifetime. Lost or expired messages are not automatically republished after publication is recorded, and a recorded publication does not prove a message remains on the queue. A queue message does not extend the five-minute seat hold or guarantee fulfillment. The outbox migration schedules legacy authorized, `CAPTURE_PENDING` and `READY_FOR_CAPTURE` payments without recorded queue publication; the legacy statuses do not prove capture.

See the repository's [Service Bus and checkout documentation](../../README.md#service-bus-emulator) for configuration, example requests and further limitations.
