import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true
  },
  build: {
    // The ASP.NET static host (IIS Express) serves this folder
    outDir: 'wwwroot',
    emptyOutDir: true
  }
});
