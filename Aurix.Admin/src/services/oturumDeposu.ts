import type { KullaniciOturum } from '../models/KullaniciOturum'

const OTURUM_ANAHTARI = 'aurix_yonetim_oturum'

type OturumGetirSecenek = {
  /** Access token süresi dolmuş olsa bile refresh için oturumu döndür. */
  suresiDolanlariAl?: boolean
}

export function oturumKaydet(oturum: KullaniciOturum): void {
  sessionStorage.setItem(OTURUM_ANAHTARI, JSON.stringify(oturum))
}

export function oturumGetir(secenek: OturumGetirSecenek = {}): KullaniciOturum | null {
  const ham = sessionStorage.getItem(OTURUM_ANAHTARI)
  if (!ham) {
    return null
  }

  try {
    const oturum = JSON.parse(ham) as KullaniciOturum
    if (!oturum.Token && !oturum.RefreshToken) {
      oturumTemizle()
      return null
    }

    const accessDoldu = !oturum.SonKullanma || new Date(oturum.SonKullanma).getTime() <= Date.now()
    if (accessDoldu) {
      // Access dolmuş ama refresh var: istenirse (otomatikTokenYenile) ya da her durumda
      // oturum bilgisi korunur — yalnızca ikisi de yoksa temizlenir.
      if (oturum.RefreshToken || secenek.suresiDolanlariAl) {
        return oturum
      }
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
  return oturumGetir({ suresiDolanlariAl: true }) !== null
}
