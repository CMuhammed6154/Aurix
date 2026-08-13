/**
 * API taban adresi — VITE_API_URL (.env.development / .env.production).
 * Production: import.meta.env.DEV false → localhost string bundle'a girmez (DCE).
 */
export const API_TABAN_ADRESI = (() => {
  const ham = import.meta.env.VITE_API_URL
  const deger = typeof ham === 'string' ? ham.trim().replace(/\/+$/, '') : ''
  if (deger) {
    return deger
  }
  if (import.meta.env.DEV) {
    return 'http://localhost:5159'
  }
  return ''
})()
