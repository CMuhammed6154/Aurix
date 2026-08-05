import type { KullaniciOturum } from '../models/KullaniciOturum'

const OTURUM_ANAHTARI = 'aurix_yonetim_oturum'

export function oturumKaydet(oturum: KullaniciOturum): void {
  sessionStorage.setItem(OTURUM_ANAHTARI, JSON.stringify(oturum))
}

export function oturumGetir(): KullaniciOturum | null {
  const ham = sessionStorage.getItem(OTURUM_ANAHTARI)
  if (!ham) {
    return null
  }

  try {
    const oturum = JSON.parse(ham) as KullaniciOturum
    if (!oturum.Token || !oturum.SonKullanma) {
      oturumTemizle()
      return null
    }

    if (new Date(oturum.SonKullanma).getTime() <= Date.now()) {
      oturumTemizle()
      return null
    }

    return oturum
  } catch {
    oturumTemizle()
    return null
  }
}

export function oturumTemizle(): void {
  sessionStorage.removeItem(OTURUM_ANAHTARI)
}

export function tokenVarMi(): boolean {
  return oturumGetir() !== null
}
