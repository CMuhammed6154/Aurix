import type {
  SistemYoneticisi,
  SistemYoneticisiGuncelleIstek,
  SistemYoneticisiOlusturIstek,
} from '../models/SistemYoneticisi'
import { apiIstek } from './apiIstemci'

type SistemYoneticisiApiYaniti = {
  id: number
  adSoyad: string
  email: string
  aktifMi: boolean
  olusturmaTarihi: string
}

function yoneticieCevir(kayit: SistemYoneticisiApiYaniti): SistemYoneticisi {
  return {
    Id: kayit.id,
    AdSoyad: kayit.adSoyad,
    Email: kayit.email,
    AktifMi: kayit.aktifMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
  }
}

async function yanitiOku(yanit: Response, hataMesaji: string): Promise<SistemYoneticisiApiYaniti> {
  if (!yanit.ok) {
    const metin = await yanit.text()
    throw new Error(metin || hataMesaji)
  }

  return (await yanit.json()) as SistemYoneticisiApiYaniti
}

export async function sistemYoneticileriniGetir(): Promise<SistemYoneticisi[]> {
  const yanit = await apiIstek('/api/sistemyoneticisi')
  if (!yanit.ok) {
    throw new Error('Sistem yöneticileri alınamadı.')
  }

  const veri = (await yanit.json()) as SistemYoneticisiApiYaniti[]
  return veri.map(yoneticieCevir)
}

export async function sistemYoneticisiGetir(id: number): Promise<SistemYoneticisi> {
  const yanit = await apiIstek(`/api/sistemyoneticisi/${id}`)
  const kayit = await yanitiOku(yanit, 'Yönetici detayı alınamadı.')
  return yoneticieCevir(kayit)
}

export async function sistemYoneticisiOlustur(
  istek: SistemYoneticisiOlusturIstek,
): Promise<SistemYoneticisi> {
  const yanit = await apiIstek('/api/sistemyoneticisi', {
    method: 'POST',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      email: istek.Email,
      sifre: istek.Sifre,
      aktifMi: istek.AktifMi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Yönetici oluşturulamadı.')
  return yoneticieCevir(kayit)
}

export async function sistemYoneticisiGuncelle(
  id: number,
  istek: SistemYoneticisiGuncelleIstek,
): Promise<SistemYoneticisi> {
  const yanit = await apiIstek(`/api/sistemyoneticisi/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      email: istek.Email,
      sifre: istek.Sifre,
      aktifMi: istek.AktifMi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Yönetici güncellenemedi.')
  return yoneticieCevir(kayit)
}

export async function sistemYoneticisiPasifYap(id: number): Promise<SistemYoneticisi> {
  const yanit = await apiIstek(`/api/sistemyoneticisi/${id}`, {
    method: 'DELETE',
  })

  const kayit = await yanitiOku(yanit, 'Yönetici pasif yapılamadı.')
  return yoneticieCevir(kayit)
}
