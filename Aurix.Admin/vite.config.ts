import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

const kok = path.dirname(fileURLToPath(import.meta.url))

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@aurix/ui': path.resolve(kok, '../packages/Aurix.UI/src'),
    },
  },
  server: {
    fs: {
      allow: [kok, path.resolve(kok, '../packages/Aurix.UI')],
    },
  },
})
