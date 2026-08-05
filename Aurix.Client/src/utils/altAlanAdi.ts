const ALT_ALAN_ANAHTARI = 'aurix_firma_alt_alan'

/**
 * Domain'den AltAlanAdi çıkarır.
 * Örnek: kuyumcua.aurix.com → kuyumcua
 * Yerel: ?altAlanAdi= → son kullanılan firma → VITE_ALT_ALAN_ADI
 */
export function altAlanAdiAl(): string {
  const params = new URLSearchParams(window.location.search)
  const queryAltAlan = params.get('altAlanAdi')?.trim()
  if (queryAltAlan) {
    const deger = queryAltAlan.toLowerCase()
    altAlanAdiKaydet(deger)
    return deger
  }

  const host = window.location.hostname.toLowerCase()

  if (host === 'localhost' || host === '127.0.0.1') {
    const kayitli = altAlanAdiOku()
    if (kayitli) {
      return kayitli
    }

    const ortam = import.meta.env.VITE_ALT_ALAN_ADI as string | undefined
    if (ortam?.trim()) {
      return ortam.trim().toLowerCase()
    }

    throw new Error(
      'Yerel geliştirmede AltAlanAdi için VITE_ALT_ALAN_ADI veya ?altAlanAdi= gerekli.',
    )
  }

  const parcalar = host.split('.')
  if (parcalar.length < 2) {
    throw new Error('Geçersiz domain. Alt alan adı çözülemedi.')
  }

  return parcalar[0]
}

export function altAlanAdiKaydet(altAlanAdi: string): void {
  const deger = altAlanAdi.trim().toLowerCase()
  if (!deger) {
    return
  }
  localStorage.setItem(ALT_ALAN_ANAHTARI, deger)
}

export function altAlanAdiOku(): string {
  return localStorage.getItem(ALT_ALAN_ANAHTARI)?.trim().toLowerCase() ?? ''
}

export function loginYoluOlustur(altAlanAdi?: string | null): string {
  const deger = (altAlanAdi?.trim() || altAlanAdiOku()).toLowerCase()
  if (!deger) {
    return '/login'
  }
  return `/login?altAlanAdi=${encodeURIComponent(deger)}`
}
