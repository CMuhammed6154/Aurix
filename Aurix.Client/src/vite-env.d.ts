/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_ALT_ALAN_ADI?: string
  /** Aurix API taban URL (örn. http://localhost:5159 veya https://API_DOMAIN) */
  readonly VITE_API_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
