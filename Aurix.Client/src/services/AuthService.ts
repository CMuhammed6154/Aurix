import { apiGovdeOku } from './apiGovde'
import type { FirmaOturum, FirmaSubeOzet } from '../models/FirmaOturum'
import { altAlanAdiKaydet } from '../utils/altAlanAdi'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { oturumGetir, oturumKaydet, oturumTemizle } from './oturumDeposu'

type AuthApiYaniti = {
  accessToken?: string
  refreshToken?: string
  token?: string
  sonKullanma: string
  kullaniciId: number
  firmaId: number
  firmaAdi: string
  kullaniciAdi?: string
  adSoyad?: string
  email?: string
  roller: string[]
  yetkiler?: string[]
  lisansModulleri?: string[]
  subeler?: {
    subeId: number
    subeGuid?: string
    SubeGuid?: string
    subeAdi: string
  }[]
}

type HataYaniti = {
  mesaj?: string
  Mesaj?: string
  hatalar?: string[]
}

function subeleriCevir(subeler: AuthApiYaniti['subeler']): FirmaSubeOzet[] {
  return (subeler ?? []).map((s) => ({
    SubeId: s.subeId,
    SubeGuid: String(s.subeGuid ?? s.SubeGuid ?? ''),
    SubeAdi: s.subeAdi,
  }))
}

async function hataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = await yanit.text()
    if (!metin.trim()) {
      return varsayilan
    }
    try {
      const hata = JSON.parse(metin) as HataYaniti | string
      if (typeof hata === 'string' && hata.trim()) {
        return hata
      }
      if (typeof hata === 'object' && hata) {
        if (hata.hatalar?.length) {
          return hata.hatalar.join(' ')
        }
        return hata.mesaj || hata.Mesaj || varsayilan
      }
    } catch {
      // HTML/stacktrace gibi düz metin
      if (metin.includes('Kullanici') && metin.includes('mevcut değil')) {
        return 'Firma veritabanı şeması eksik veya bozuk. Yönetim panelinden firmayı kontrol edin.'
      }
      if (metin.length < 300) {
        return metin
      }
    }
  } catch {
    // varsayılan
  }
  return varsayilan
}

function yanittanOturum(veri: AuthApiYaniti, altAlanAdi: string, onceki?: FirmaOturum | null): FirmaOturum {
  const accessToken = veri.accessToken || veri.token || ''
  const refreshToken = veri.refreshToken || onceki?.RefreshToken || ''
  const kullaniciAdi = veri.kullaniciAdi || veri.adSoyad || onceki?.KullaniciAdi || ''
  const subeler = subeleriCevir(veri.subeler)
  const normalizeAltAlan = altAlanAdi.trim().toLowerCase()
  altAlanAdiKaydet(normalizeAltAlan)

  let aktifSubeId = onceki?.AktifSubeId ?? null
  if (aktifSubeId !== null && !subeler.some((s) => s.SubeId === aktifSubeId)) {
    aktifSubeId = null
  }
  if (aktifSubeId === null && subeler.length > 0) {
    aktifSubeId = subeler[0].SubeId
  }

  return {
    Token: accessToken,
    AccessToken: accessToken,
    RefreshToken: refreshToken,
    SonKullanma: veri.sonKullanma,
    KullaniciId: veri.kullaniciId,
    FirmaId: veri.firmaId,
    FirmaAdi: veri.firmaAdi,
    AltAlanAdi: normalizeAltAlan,
    KullaniciAdi: kullaniciAdi,
    AdSoyad: veri.adSoyad || kullaniciAdi,
    Email: veri.email || onceki?.Email || '',
    Roller: veri.roller ?? [],
    Yetkiler: veri.yetkiler ?? [],
    LisansModulleri: veri.lisansModulleri ?? [],
    Subeler: subeler,
    AktifSubeId: aktifSubeId,
    GirisTarihi: onceki?.GirisTarihi || new Date().toISOString(),
  }
}

export async function login(
  email: string,
  sifre: string,
  altAlanAdi: string,
): Promise<FirmaOturum> {
  const yanit = await fetch(`${API_TABAN_ADRESI}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      email,
      sifre,
      altAlanAdi,
    }),
  })

  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'E-posta veya şifre hatalı.'))
  }

  const veri = (await apiGovdeOku<AuthApiYaniti>(yanit))
  return yanittanOturum(veri, altAlanAdi)
}

export async function refreshTokenYenile(
  refreshToken: string,
  altAlanAdi: string,
): Promise<FirmaOturum> {
  const yanit = await fetch(`${API_TABAN_ADRESI}/api/auth/refresh`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      refreshToken,
      altAlanAdi,
    }),
  })

  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Oturum yenilenemedi.'))
  }

  const veri = (await apiGovdeOku<AuthApiYaniti>(yanit))
  const onceki = oturumGetir({ suresiDolanlariAl: true })
  const oturum = yanittanOturum(veri, altAlanAdi, onceki)
  oturumKaydet(oturum)
  return oturum
}

export async function logout(): Promise<void> {
  const oturum = oturumGetir({ suresiDolanlariAl: true })
  if (oturum?.RefreshToken && oturum.AltAlanAdi) {
    try {
      await fetch(`${API_TABAN_ADRESI}/api/auth/logout`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          refreshToken: oturum.RefreshToken,
          altAlanAdi: oturum.AltAlanAdi,
        }),
      })
    } catch {
      // Yerel oturum yine temizlenecek.
    }
  }

  oturumTemizle()
}

let yenilemePromise: Promise<FirmaOturum | null> | null = null

/** Access token 401 olduğunda tek seferlik refresh dener. */
export async function otomatikTokenYenile(): Promise<FirmaOturum | null> {
  if (yenilemePromise) {
    return yenilemePromise
  }

  yenilemePromise = (async () => {
    const oturum = oturumGetir({ suresiDolanlariAl: true })
    if (!oturum?.RefreshToken || !oturum.AltAlanAdi) {
      oturumTemizle()
      return null
    }

    try {
      return await refreshTokenYenile(oturum.RefreshToken, oturum.AltAlanAdi)
    } catch {
      oturumTemizle()
      return null
    } finally {
      yenilemePromise = null
    }
  })()

  return yenilemePromise
}
