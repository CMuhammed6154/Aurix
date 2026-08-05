/** Standart sayfalama zarfı (ApiYanit.veri içinde). */

export type SayfalamaYanit<T> = {
  toplamKayit?: number
  ToplamKayit?: number
  sayfa?: number
  Sayfa?: number
  sayfaBoyutu?: number
  SayfaBoyutu?: number
  toplamSayfa?: number
  ToplamSayfa?: number
  veriler?: T[]
  Veriler?: T[]
}

export type SayfalamaParametre = {
  sayfa?: number
  sayfaBoyutu?: number
}

export function sayfalamaQuery(p?: SayfalamaParametre & Record<string, string | number | boolean | undefined | null>): string {
  const params = new URLSearchParams()
  params.set('sayfa', String(p?.sayfa ?? 1))
  params.set('sayfaBoyutu', String(p?.sayfaBoyutu ?? 20))
  if (p) {
    for (const [k, v] of Object.entries(p)) {
      if (k === 'sayfa' || k === 'sayfaBoyutu') continue
      if (v === undefined || v === null || v === '') continue
      params.set(k, String(v))
    }
  }
  return params.toString()
}

export function sayfalamaOku<T>(veri: SayfalamaYanit<T> | T[] | null | undefined): {
  veriler: T[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  toplamSayfa: number
} {
  if (Array.isArray(veri)) {
    return {
      veriler: veri,
      toplamKayit: veri.length,
      sayfa: 1,
      sayfaBoyutu: veri.length || 20,
      toplamSayfa: 1,
    }
  }

  const veriler = veri?.veriler ?? veri?.Veriler ?? []
  return {
    veriler,
    toplamKayit: Number(veri?.toplamKayit ?? veri?.ToplamKayit ?? veriler.length),
    sayfa: Number(veri?.sayfa ?? veri?.Sayfa ?? 1),
    sayfaBoyutu: Number(veri?.sayfaBoyutu ?? veri?.SayfaBoyutu ?? 20),
    toplamSayfa: Number(veri?.toplamSayfa ?? veri?.ToplamSayfa ?? 0),
  }
}
