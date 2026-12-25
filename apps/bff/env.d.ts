export { };

declare global {
  namespace NodeJS {
    interface ProcessEnv {
      LOCATION_API_URL?: string;
      BOOKING_API_URL?: string;
      SHOWTIME_API_URL?: string;
      FULFILMENT_API_URL?: string;
    }
  }
}