import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// changeOrigin: false zostawia nagłówek Host = localhost:5173. Backend buduje z niego adres powrotu dla Google,
// który musi się zgadzać z adresem wpisanym w Google Cloud Console.
const Proxy_Backendu = { target: 'http://localhost:5205', changeOrigin: false };

// W trybie dev frontend i API są pod jednym adresem dzięki proxy, więc ciasteczko sesji działa bez CORS.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': Proxy_Backendu,
      '/signin-google': Proxy_Backendu,
      '/swagger': Proxy_Backendu,
    },
  },
  build: {
    outDir: '../Backend/wwwroot',
    emptyOutDir: true,
  },
});
