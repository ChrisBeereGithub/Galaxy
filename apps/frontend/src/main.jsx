import { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './style.css';

function App() {
  const [result, setResult] = useState(null);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    fetch('/api/status', { signal: controller.signal })
      .then(async (response) => {
        const body = await response.json();
        if (!response.ok && !body.services) throw new Error(`Request failed (${response.status})`);
        setResult(body);
      })
      .catch((reason) => {
        if (reason.name !== 'AbortError') setError(reason.message);
      });
    return () => controller.abort();
  }, []);

  return (
    <main>
      <h1>Galaxy</h1>
      <p>Local stack status</p>
      {error && <p role="alert">Could not load service status: {error}</p>}
      {!error && !result && <p>Loading...</p>}
      {result && <ul>{result.services.map((service) => (
        <li key={service.name}>
          <strong>{service.name}</strong>: {service.ok ? 'connected' : 'unavailable'}
          {service.schema && ` (${service.schema})`}
          {service.error && ` - ${service.error}`}
        </li>
      ))}</ul>}
    </main>
  );
}

createRoot(document.getElementById('root')).render(<App />);
