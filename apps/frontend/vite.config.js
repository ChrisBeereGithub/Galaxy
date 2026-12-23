import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig(({ command }) => {
  const gatewayUrl = process.env.GATEWAY_URL;
  if (command === 'serve' && !gatewayUrl) {
    throw new Error('GATEWAY_URL must be configured by the AppHost.');
  }
  return {
    plugins: [react()],
    server: {
      proxy: {
        '/api': {
          target: gatewayUrl,
          changeOrigin: true,
        },
      },
    },
  };
});
