# Booking API components

The booking flow is **reserve seats -> authorize and queue checkout -> check fulfillment -> external capture -> confirm capture and complete the queue message**.

## Reservations

`POST /reservations` creates a booking and holds the requested seats for five minutes. 
The reservation service rejects conflicting holds, records the original seats and prices for later verification, and can reclaim expired managed reservations.

## Checkout

`POST /bookings/{id}/checkout` verifies the reservation and records a simulated GBP authorization. 
Use `success` or `authorization_declined` as the outcome; the former `capture_failed` outcome is no longer accepted because capture is external.

For a successful authorization, checkout publishes a message directly to the `booking-checkout` Service Bus queue in a session identified by the booking ID. Repeated checkout requests reuse the payment; if publication failed, retry the same request to try again. A declined authorization is not queued. A broker failure returns 503. SQL and Service Bus are not atomic: an interrupted send or database commit can cause duplicate messages on retry.

The checkout hosted service expires old reservations and voids their simulated authorizations. It does not dispatch or consume checkout messages in the background.

`GET /bookings/{id}/checkout/readiness` returns `bookingId`, `status`, `readyToCapture` and `expiresAt`, or 404 when no checkout exists.

It checks the payment and reservation directly: readiness is true when the authorization was published to the queue and the hold remains fulfillable. The request does not change payment or booking state or remove the message. This is a point-in-time result, not a guarantee that the reservation will remain valid during capture. `GET /bookings/{id}/checkout` returns payment status and amount.

After an external capture succeeds, `POST /bookings/{id}/checkout/capture-confirmation` with no body records the simulated confirmation and immediately returns the payment result. 
If the payment is authorized and the reservation is still fulfillable, its status becomes `CAPTURED` and the booking and seats become `CONFIRMED`.
Otherwise it becomes `CAPTURE_REVIEW` for manual reconciliation; the API does not silently discard a late confirmation or confirm an unfulfillable booking.
After capture commits, the API completes the messages in that booking's queue session. Repeated confirmations return the existing result; if queue completion fails, the API returns 503 and the client should retry confirmation, since capture may already be recorded. A missing checkout returns 409. Confirmation rechecks eligibility independently and does not require a prior readiness request. Review cases retain the queued message. If a message has disappeared or settlement succeeded but the SQL update failed, manual reconciliation may be required.

## Bookings

The `/bookings` endpoints provide general booking operations: listing, retrieving, creating, updating and deleting bookings. 
The booking service prevents generic updates or deletion of reservations managed by the checkout flow, returning a conflict instead. 
Booking-specific contracts and repositories are colocated under `Bookings`; the database context, entities and migrations remain shared under `Data`.

## Limitations

Reservation and checkout are currently a **Development-only simulation**. 
They accept caller-supplied seat IDs and prices, do not call a payment provider, and are not suitable for real payments or production reservations.
The API does not authenticate capture confirmations or verify provider events. No provider webhook or BFF integration is implemented; the API has no authentication and must not be exposed publicly.
See the repository's [Service Bus and checkout documentation](../../README.md#service-bus-emulator) for configuration, example requests and further limitations.
