import type { FirmaOturum } from '../models/FirmaOturum'

const OTURUM_ANAHTARI = 'aurix_firma_oturum'

type OturumGetirSecenek = {
  /** Access token süresi dolmuş olsa bile refresh için oturumu döndür. */
  suresiDolanlariAl?: boolean
}

function oturumuNormalizeEt(oturum: FirmaOturum): FirmaOturum {
  const kullaniciAdi = oturum.KullaniciAdi || oturum.AdSoyad || ''
  const accessToken = oturum.AccessToken || oturum.Token || ''
  const subeler = oturum.Subeler ?? []
  let aktifSubeId = oturum.AktifSubeId ?? null

  if (aktifSubeId !== null && !subeler.some((s) => s.SubeId === aktifSubeId)) {
    aktifSubeId = null
  }

  if (aktifSubeId === null && subeler.length > 0) {
    aktifSubeId = subeler[0].SubeId
  }

  return {
    ...oturum,
    Token: accessToken,
    AccessToken: accessToken,
    RefreshToken: oturum.RefreshToken || '',
    AltAlanAdi: (oturum.AltAlanAdi ?? '').trim().toLowerCase(),
    KullaniciAdi: kullaniciAdi,
    AdSoyad: oturum.AdSoyad || kullaniciAdi,
    Email: oturum.Email || '',
    Roller: oturum.Roller ?? [],
    Yetkiler: oturum.Yetkiler ?? [],
    LisansModulleri: oturum.LisansModulleri ?? [],
    Subeler: subeler,
    AktifSubeId: aktifSubeId,
  }
}

export function oturumKaydet(oturum: FirmaOturum): void {
  sessionStorage.setItem(OTURUM_ANAHTARI, JSON.stringify(oturumuNormalizeEt(oturum)))
}

export function oturumGetir(secenek: OturumGetirSecenek = {}): FirmaOturum | null {
  const ham = sessionStorage.getItem(OTURUM_ANAHTARI)
  if (!ham) {
    return null
  }

  try {
    const oturum = oturumuNormalizeEt(JSON.parse(ham) as FirmaOturum)
    if (!oturum.AccessToken && !oturum.RefreshToken) {
      oturumTemizle()
      return null
    }

    const accessDoldu =
      !oturum.SonKullanma || new Date(oturum.SonKullanma).getTime() <= Date.now()

    if (accessDoldu) {
      if (secenek.suresiDolanlariAl && oturum.RefreshToken) {
        return oturum
      }
      if (oturum.RefreshToken) {
        // Access dolmuş ama refresh var: oturum bilgisi korunur (API refresh edecek)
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
  const oturum = oturumGetir({ suresiDolanlariAl: true })
  return !!oturum && (!!oturum.AccessToken || !!oturum.RefreshToken)
}

export function accessTokenGecerliMi(): boolean {
  const oturum = oturumGetir({ suresiDolanlariAl: true })
  if (!oturum?.AccessToken || !oturum.SonKullanma) {
    return false
  }
  return new Date(oturum.SonKullanma).getTime() > Date.now()
}
