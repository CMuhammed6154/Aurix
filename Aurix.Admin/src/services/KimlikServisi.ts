import type { KullaniciOturum } from '../models/KullaniciOturum'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { oturumKaydet, oturumTemizle } from './oturumDeposu'

type GirisApiYaniti = {
  token: string
  sonKullanma: string
  sistemYoneticisiId: number
  email: string
  adSoyad: string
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

  const veri = (await apiGovdeOku<GirisApiYaniti>(yanit))
  const oturum: KullaniciOturum = {
    Token: veri.token,
    SonKullanma: veri.sonKullanma,
    SistemYoneticisiId: veri.sistemYoneticisiId,
    Email: veri.email,
    AdSoyad: veri.adSoyad,
  }

  oturumKaydet(oturum)
  return oturum
}

export async function cikisYap(): Promise<void> {
  try {
    await apiIstek('/api/kimlik/cikis', { method: 'POST' })
  } catch {
    // Çıkış logu başarısız olsa da oturum temizlenir.
  } finally {
    oturumTemizle()
  }
}
