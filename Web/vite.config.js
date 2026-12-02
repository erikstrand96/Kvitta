import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

const clientDirectory = dirname(fileURLToPath(import.meta.url));

export default defineConfig({
  root: clientDirectory,
  plugins: [react()],
  build: {
    outDir: resolve(clientDirectory, '../Kvitta/wwwroot'),
    emptyOutDir: true
  },
  server: {
    proxy: {
      '/valuables': 'http://localhost:5209'
    }
  }
});