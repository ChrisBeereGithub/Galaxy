export const dynamic = 'force-dynamic';

const services = [
  ['LocationApi', 'LOCATION_API_URL'],
  ['BookingApi', 'BOOKING_API_URL'],
  ['ShowtimeApi', 'SHOWTIME_API_URL'],
  ['FulfilmentApi', 'FULFILMENT_API_URL'],
];

async function getStatus([name, variable]) {
  const url = process.env[variable];
  if (!url) return { name, ok: false, error: `${variable} is not configured` };
  try {
    const response = await fetch(new URL('/status', url), {
      cache: 'no-store',
      signal: AbortSignal.timeout(5000),
    });
    if (!response.ok) return { name, ok: false, error: `HTTP ${response.status}` };
    const status = await response.json();
    return { name, ok: true, schema: status.schema };
  } catch (error) {
    console.error(`Failed to reach ${name}:`, error);
    return { name, ok: false, error: 'Service request failed' };
  }
}

export async function GET() {
  const results = await Promise.all(services.map(getStatus));
  return Response.json({ services: results }, { status: results.every((item) => item.ok) ? 200 : 503 });
}
