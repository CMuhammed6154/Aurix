const ALT_ALAN_ANAHTARI = 'aurix_firma_alt_alan'

/** Firma kodu olamayacak, uygulamaya ait ilk yol parçaları. */
const AYRILMIS_YOLLAR = new Set([
  'login',
  'sifremi-unuttum',
  'sifre-sifirla',
  'firma',
  'dashboard',
  'assets',
  'api',
  'yonetim',
  'app',
  'www',
])

/** Firma kodu biçimi: küçük harf, rakam, tire. */
const ALT_ALAN_DESENI = /^[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?$/

/** Firma kodu taşımayan ortak host etiketleri (aurixtr.com, app.aurixtr.com …). */
const ORTAK_HOST_ETIKETLERI = new Set(['app', 'www', 'yonetim', 'api'])

export function altAlanGecerliMi(deger: string): boolean {
  return ALT_ALAN_DESENI.test(deger) && !AYRILMIS_YOLLAR.has(deger)
}

/** URL yolunun ilk parçası firma kodu ise döndürür: /colak → colak */
export function yoldanAltAlanAl(pathname: string = window.location.pathname): string {
  const ilk = pathname.split('/').filter(Boolean)[0]?.trim().toLowerCase() ?? ''
  return altAlanGecerliMi(ilk) ? ilk : ''
}

/**
 * Firma kodunu çözer. Öncelik:
 *  1) URL yolu            https://aurixtr.com/colak
 *  2) ?altAlanAdi=        eski bağlantılar (app.aurixtr.com/login?altAlanAdi=colak)
 *  3) Alt alan adı        colak.aurixtr.com (ortak host değilse)
 *  4) Son kullanılan firma (localStorage) / VITE_ALT_ALAN_ADI (yalnız yerel)
 */
export function altAlanAdiAl(): string {
  const yoldan = yoldanAltAlanAl()
  if (yoldan) {
    altAlanAdiKaydet(yoldan)
    return yoldan
  }

  const params = new URLSearchParams(window.location.search)
  const queryAltAlan = params.get('altAlanAdi')?.trim().toLowerCase()
  if (queryAltAlan && ALT_ALAN_DESENI.test(queryAltAlan)) {
    altAlanAdiKaydet(queryAltAlan)
    return queryAltAlan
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
      'Firma kodu çözülemedi. Giriş adresi /firma-kodu biçiminde olmalıdır (örn. /colak).',
    )
  }

  const parcalar = host.split('.')
  if (parcalar.length > 2 && !ORTAK_HOST_ETIKETLERI.has(parcalar[0])) {
    // Eski yapı: firma.aurixtr.com
    return parcalar[0]
  }

  // Ortak host (aurixtr.com, app.aurixtr.com): firma kodu yoldan gelmeli.
  const kayitli = altAlanAdiOku()
  if (kayitli) {
    return kayitli
  }
  throw new Error('Firma kodu çözülemedi. Giriş adresi /firma-kodu biçiminde olmalıdır (örn. /colak).')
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

/** Firma giriş yolu: /colak (kod yoksa /login). */
export function loginYoluOlustur(altAlanAdi?: string | null): string {
  const deger = (altAlanAdi?.trim() || altAlanAdiOku()).toLowerCase()
  if (!altAlanGecerliMi(deger)) {
    return '/login'
  }
  return `/${encodeURIComponent(deger)}`
}
