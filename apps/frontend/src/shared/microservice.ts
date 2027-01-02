/// <reference types="vite/client" />

import { MICROSERVICE } from "./constants";

export type Service = { name: string; url: string | undefined };

export const microservices: Service[] = [
  { name: MICROSERVICE.LOCATION_API, url: import.meta.env.VITE_LOCATION_API_URL },
  { name: MICROSERVICE.BOOKING_API, url: import.meta.env.VITE_BOOKING_API_URL },
  { name: MICROSERVICE.SHOWTIME_API, url: import.meta.env.VITE_SHOWTIME_API_URL },
  { name: MICROSERVICE.FULFILMENT_API, url: import.meta.env.VITE_FULFILMENT_API_URL },
];