/// <reference types="vitest" />
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  resolve: {
    preserveSymlinks: true,
  },
  plugins: [react()],
  build: {
    rollupOptions: {
      output: {
        manualChunks(id) {
          const norm = id.replace(/\\/g, '/');
          if (norm.includes('/node_modules/')) {
            if (norm.includes('/lucide-react/')) return 'lucide-icons';
            if (norm.includes('/react-dom/') || norm.includes('/react/') || norm.includes('/scheduler/')) {
              return 'react-vendor';
            }
            return 'vendor';
          }
          if (norm.includes('/src/i18n/')) {
            if (norm.includes('/esPhraseDictionary')) return 'vortex-i18n-es';
            if (norm.includes('/enPhraseDictionary')) return 'vortex-i18n-en';
            return 'vortex-i18n';
          }
          if (norm.includes('/src/api/')) return 'api-client';
          if (norm.includes('/src/components/vortex/')) return 'vortex-ui';
          if (norm.includes('/src/components/modular/')) return 'vortex-modular';
          if (norm.includes('/src/navigation/')) return 'vortex-nav';
        },
      },
    },
  },
  server: {
    fs: {
      strict: false,
    },
    host: '0.0.0.0',
    port: 3000,
    proxy: {
      '/api': {
        target: 'http://localhost:5175',
        changeOrigin: true,
        secure: false,
      },
    },
  },
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: './src/test/setup.ts',
  },
});
