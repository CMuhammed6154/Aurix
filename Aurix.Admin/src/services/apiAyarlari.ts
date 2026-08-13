/**
 * API / Client taban adresleri — VITE_API_URL, VITE_CLIENT_URL.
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

export const CLIENT_TABAN_ADRESI = (() => {
  const ham = import.meta.env.VITE_CLIENT_URL
  const deger = typeof ham === 'string' ? ham.trim().replace(/\/+$/, '') : ''
  if (deger) {
    return deger
  }
  if (import.meta.env.DEV) {
    return 'http://localhost:5174'
  }
  return ''
})()
