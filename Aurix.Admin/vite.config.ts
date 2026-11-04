import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'

const kok = path.dirname(fileURLToPath(import.meta.url))

function productionUrlDogrula(url: string, degisken: string) {
  const deger = url.trim()
  if (!deger) {
    throw new Error(`Production build: ${degisken} zorunludur (.env.production).`)
  }
  if (/localhost|127\.0\.0\.1/i.test(deger)) {
    throw new Error(`Production build: ${degisken} localhost/127.0.0.1 içeremez.`)
  }
  if (!/^https:\/\//i.test(deger)) {
    throw new Error(`Production build: ${degisken} https:// ile başlamalıdır.`)
  }
}

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, kok, '')
  if (mode === 'production') {
    productionUrlDogrula(env.VITE_API_URL ?? '', 'VITE_API_URL')
    productionUrlDogrula(env.VITE_CLIENT_URL ?? '', 'VITE_CLIENT_URL')
  }

  return {
    plugins: [react()],
    resolve: {
      alias: {
        '@aurix/ui': path.resolve(kok, '../packages/Aurix.UI/src'),
      },
    },
    server: {
      port: 5173,
      fs: {
        allow: [kok, path.resolve(kok, '../packages/Aurix.UI')],
      },
    },
  }
})
