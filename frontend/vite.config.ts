import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const apiUrl = 'https://localhost:7050';

// https://vite.dev/config/
export default defineConfig({
    plugins: [react()],
    server: {
        proxy: {
            '/api': { target: apiUrl, secure: false },
            '/health': { target: apiUrl, secure: false },
        },
    },
})
