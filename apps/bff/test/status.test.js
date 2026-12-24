import test from 'node:test';
import assert from 'node:assert/strict';
import { GET } from '../app/api/status/route.js';

const variables = ['LOCATION_API_URL', 'BOOKING_API_URL', 'SHOWTIME_API_URL', 'FULFILMENT_API_URL'];

test('status aggregates all four services and reports failures', async (t) => {
  const originalFetch = globalThis.fetch;
  const originalEnv = Object.fromEntries(variables.map((key) => [key, process.env[key]]));
  t.after(() => {
    globalThis.fetch = originalFetch;
    for (const key of variables) {
      if (originalEnv[key] === undefined) delete process.env[key];
      else process.env[key] = originalEnv[key];
    }
  });

  variables.forEach((key, index) => { process.env[key] = `http://service${index}.test`; });
  const requested = [];
  globalThis.fetch = async (url) => {
    requested.push(url.href);
    return Response.json({ schema: url.hostname });
  };
  const success = await GET();
  assert.equal(success.status, 200);
  assert.deepEqual(requested.sort(), variables.map((_, index) => `http://service${index}.test/status`).sort());
  const successfulServices = (await success.json()).services;
  assert.deepEqual(successfulServices.map((service) => service.name), ['LocationApi', 'BookingApi', 'ShowtimeApi', 'FulfilmentApi']);
  assert.deepEqual(successfulServices.map((service) => service.ok), [true, true, true, true]);

  delete process.env.BOOKING_API_URL;
  globalThis.fetch = async (url) => url.hostname === 'service2.test'
    ? new Response(null, { status: 503 })
    : Response.json({ schema: url.hostname });
  const failure = await GET();
  assert.equal(failure.status, 503);
  const { services } = await failure.json();
  assert.equal(services[1].error, 'BOOKING_API_URL is not configured');
  assert.equal(services[2].error, 'HTTP 503');
  assert.equal(services[0].ok, true);
  assert.equal(services[3].ok, true);
});
