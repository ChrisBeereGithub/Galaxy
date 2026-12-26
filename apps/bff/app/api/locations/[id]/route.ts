import { HTTP_STATUS } from '@/bff/app/lib/constants';
import { getServiceJson } from '@/bff/app/lib/service-client';

export const dynamic = 'force-dynamic';

const baseUrl = process.env.LOCATION_API_URL;
const route = '/locations/';

type RouteContext = {
  params: Promise<{ id: string }>;
}

export async function GET(
  _request: Request,
  { params }: RouteContext,
): Promise<Response> {

  const { id } = await params;

  return getServiceJson({
    baseUrl: baseUrl,
    path: `${route}${encodeURIComponent(id)}`,
    serviceName: 'Location service',
    expectedErrors: {
      [HTTP_STATUS.NOT_FOUND]: 'Location not found',
      [HTTP_STATUS.BAD_REQUEST]: 'Invalid LocationId'
    },
  });    
}