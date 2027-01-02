import {
  HTTP_VERB,
  HTTP_STATUS,
  MICROSERVICE,
  SERVICE_REQUEST_TIMEOUT_MS,
  TIMEOUT_ERROR,
} from "@/shared/constants";

import { microservices } from "@/shared/microservice";

export type CommonMicroserviceApiOptions = {
  path: string;
  microservice: (typeof MICROSERVICE)[keyof typeof MICROSERVICE];
};

export type CallMicroserviceApiOptions<TRequest> =
  CommonMicroserviceApiOptions &
    (
      | { httpVerb: typeof HTTP_VERB.GET; payload?: never }
      | {
          httpVerb: typeof HTTP_VERB.POST | typeof HTTP_VERB.PUT;
          payload: TRequest;
        }
      | { httpVerb: typeof HTTP_VERB.DELETE; payload?: never }
    );

/**
 * Sends a request to a configured downstream microservice.
 * HTTP responses, timeout failures, and network failures are returned as a
 * native Response containing the status and JSON error or success payload.
 *
 * @typeParam TRequest - The request payload type; unused by GET and DELETE requests.
 * @typeParam TResponse - The expected JSON payload type for successful responses.
 */
export async function callMicroserviceApi<TRequest, TResponse>({
  httpVerb,
  path,
  microservice,
  payload,
}: CallMicroserviceApiOptions<TRequest>): Promise<Response> {
  try {
    const url = microservices.find((s): boolean => s.name === microservice)?.url;

    if (!url) {
      console.error(`${microservice} URL is not configured`);
      return Response.json(
        { error: `${microservice} URL is not configured` },
        { status: HTTP_STATUS.SERVICE_UNAVAILABLE },
      );
    }

    const response = await fetch(new URL(path, url), {
      method: httpVerb,
      cache: "no-store",
      signal: AbortSignal.timeout(SERVICE_REQUEST_TIMEOUT_MS),
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });

    // Preserve no-body success statuses without attempting JSON deserialization.
    if (response.status === HTTP_STATUS.NO_CONTENT) {
      return new Response(null, { status: HTTP_STATUS.NO_CONTENT });
    }

    if (response.status === HTTP_STATUS.RESET_CONTENT) {
      return new Response(null, { status: HTTP_STATUS.RESET_CONTENT });
    }

    if (!response.ok) {
      return response;
    }

    let data: TResponse;

    // Only successful responses are deserialized; invalid JSON is a bad gateway response.
    try {
      data = (await response.json()) as TResponse;
    } catch (error) {
      if (error instanceof Error && error.name === TIMEOUT_ERROR) {
        throw error;
      }
      console.error(`${microservice} returned invalid JSON`, error);
      return Response.json(
        { error: `${microservice} returned an invalid response` },
        { status: HTTP_STATUS.BAD_GATEWAY },
      );
    }

    return Response.json(data, { status: response.status });
  } catch (error) {
    console.error(`Failed to fetch from ${microservice}:`, error);

    // Return timeout failures separately from unavailable or unreachable services.
    if (error instanceof Error && error.name === TIMEOUT_ERROR) {
      const serviceTimedout = { error: `${microservice} timed out` };
      return Response.json(serviceTimedout, {
        status: HTTP_STATUS.GATEWAY_TIMEOUT,
      });
    }

    const serviceUnavailable = { error: `${microservice} unavailable` };
    return Response.json(serviceUnavailable, {
      status: HTTP_STATUS.SERVICE_UNAVAILABLE,
    });
  }
}
