import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'https://backend-new2027-g3afd9azfvfvfjfu.centralindia-01.azurewebsites.net',
        changeOrigin: true,
      },
    },
  },
})
