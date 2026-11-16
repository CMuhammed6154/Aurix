import type { KullaniciOturum } from '../models/KullaniciOturum'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { oturumGetir, oturumKaydet, oturumTemizle } from './oturumDeposu'

type GirisApiYaniti = {
  token: string
  refreshToken?: string
  sonKullanma: string
  sistemYoneticisiId: number
  email: string
  adSoyad: string
}

function yanittanOturum(veri: GirisApiYaniti, onceki?: KullaniciOturum | null): KullaniciOturum {
  return {
    Token: veri.token,
    RefreshToken: veri.refreshToken || onceki?.RefreshToken || '',
    SonKullanma: veri.sonKullanma,
    SistemYoneticisiId: veri.sistemYoneticisiId,
    Email: veri.email,
    AdSoyad: veri.adSoyad,
  }
}

export async function girisYap(email: string, sifre: string): Promise<KullaniciOturum> {
  const yanit = await fetch(`${API_TABAN_ADRESI}/api/kimlik/giris`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, sifre }),
  })

  if (!yanit.ok) {
    throw new Error('E-posta veya şifre hatalı.')
  }

  const veri = await apiGovdeOku<GirisApiYaniti>(yanit)
  const oturum = yanittanOturum(veri)
  oturumKaydet(oturum)
  return oturum
}

/** Access token süresi dolduğunda refresh token ile yeni token çifti alır (C-19). */
export async function tokenYenile(refreshToken: string): Promise<KullaniciOturum> {
  const yanit = await fetch(`${API_TABAN_ADRESI}/api/kimlik/yenile`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken }),
  })

  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Oturum yenilenemedi.'))
  }

  const veri = await apiGovdeOku<GirisApiYaniti>(yanit)
  const onceki = oturumGetir({ suresiDolanlariAl: true })
  const oturum = yanittanOturum(veri, onceki)
  oturumKaydet(oturum)
  return oturum
}

export async function cikisYap(): Promise<void> {
  // apiIstemci.ts kullanılmaz: apiIstemci → tokenYenile (bu dosya) bağımlılığıyla döngü oluşmasın.
  try {
    const oturum = oturumGetir({ suresiDolanlariAl: true })
    if (oturum?.Token) {
      await fetch(`${API_TABAN_ADRESI}/api/kimlik/cikis`, {
        method: 'POST',
        headers: { Authorization: `Bearer ${oturum.Token}` },
      })
    }
  } catch {
    // Çıkış logu/refresh iptali başarısız olsa da yerel oturum temizlenir.
  } finally {
    oturumTemizle()
  }
}

let yenilemePromise: Promise<KullaniciOturum | null> | null = null

/**
 * Access token 401 olduğunda tek seferlik refresh dener. Eşzamanlı isteklerde aynı anda birden
 * fazla yenileme yapılmasını engellemek için modül seviyesinde paylaşılan promise kullanılır (C-19).
 */
export async function otomatikTokenYenile(): Promise<KullaniciOturum | null> {
  if (yenilemePromise) {
    return yenilemePromise
  }

  yenilemePromise = (async () => {
    const oturum = oturumGetir({ suresiDolanlariAl: true })
    if (!oturum?.RefreshToken) {
      oturumTemizle()
      return null
    }

    try {
      return await tokenYenile(oturum.RefreshToken)
    } catch {
      oturumTemizle()
      return null
    } finally {
      yenilemePromise = null
    }
  })()

  return yenilemePromise
}
