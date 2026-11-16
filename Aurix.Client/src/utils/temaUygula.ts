const DEPO_ANAHTARI = 'aurix-tema-tercihi'

type TemaTercihi = { tema: string; yogunluk: string }

/** data-tema / data-yogunluk niteliklerini <html> köküne yazar. */
export function temaUygula(tema: string, yogunluk: string): void {
  document.documentElement.setAttribute('data-tema', tema)
  document.documentElement.setAttribute('data-yogunluk', yogunluk)
}

/** Son bilinen tercihi localStorage'a yazar (sonraki açılışta anında uygulanır). */
export function temaYerelKaydet(kullaniciId: number, tema: string, yogunluk: string): void {
  try {
    const tumu = temaYerelTumunuOku()
    tumu[kullaniciId] = { tema, yogunluk }
    localStorage.setItem(DEPO_ANAHTARI, JSON.stringify(tumu))
  } catch {
    // localStorage erişilemiyor — sessizce geç
  }
}

export function temaYerelOku(kullaniciId: number): TemaTercihi | null {
  try {
    return temaYerelTumunuOku()[kullaniciId] ?? null
  } catch {
    return null
  }
}

function temaYerelTumunuOku(): Record<number, TemaTercihi> {
  try {
    const ham = localStorage.getItem(DEPO_ANAHTARI)
    return ham ? (JSON.parse(ham) as Record<number, TemaTercihi>) : {}
  } catch {
    return {}
  }
}
