import {
  HTTP_STATUS,
  SERVICE_REQUEST_TIMEOUT_MS,
  TIMEOUT_ERROR,
} from '@/bff/app/lib/constants';

type GetServiceJsonOptions = {
  baseUrl: string | undefined;
  path: string;
  serviceName: string;
  expectedErrors?: Partial<Record<number, string>>;
};

export async function getServiceJson({
  baseUrl,
  path,
  serviceName,
  expectedErrors = {},
}: GetServiceJsonOptions): Promise<Response> {
  if (!baseUrl) {
    console.error(`${serviceName} URL is not configured`);

    return Response.json(
      { error: `${serviceName} unavailable` },
      { status: HTTP_STATUS.SERVICE_UNAVAILABLE },
    );
  }

  try {
    const response = await fetch(new URL(path, baseUrl), {
      cache: 'no-store',
      signal: AbortSignal.timeout(SERVICE_REQUEST_TIMEOUT_MS),
    });

    const expectedError = expectedErrors[response.status];

    if (expectedError) {
      return Response.json(
        { error: expectedError },
        { status: response.status },
      );
    }

    if (!response.ok) {
      console.error(`${serviceName} returned HTTP ${response.status}`);

      return Response.json(
        { error: `${serviceName} request failed` },
        { status: HTTP_STATUS.BAD_GATEWAY },
      );
    }

    if (response.status === HTTP_STATUS.NO_CONTENT) {
      return new Response(null, { status: HTTP_STATUS.NO_CONTENT });
    }

    const data = await response.json();
    return Response.json(data);
  } catch (error) {
    console.error(`Failed to fetch from ${serviceName}:`, error);

    if (error instanceof Error && error.name === TIMEOUT_ERROR) {
      return Response.json(
        { error: `${serviceName} timed out` },
        { status: HTTP_STATUS.GATEWAY_TIMEOUT },
      );
    }

    return Response.json(
      { error: `${serviceName} unavailable` },
      { status: HTTP_STATUS.SERVICE_UNAVAILABLE },
    );
  }
}