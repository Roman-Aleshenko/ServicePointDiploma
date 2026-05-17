import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000, // оставим 3000, можете изменить
    proxy: {
      '/api': {
        target: 'https://localhost:7058',
        changeOrigin: true,
        secure: false
      },
      '/chatHub': {
        target: 'https://localhost:7058',
        ws: true,
        changeOrigin: true,
        secure: false
      }
    }
  }
});