import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

export type Uyari = {
  Tur: string
  Seviye: 'Bilgi' | 'Uyari' | 'Kritik' | string
  Baslik: string
  Mesaj: string
  Yol?: string | null
}

type UyariApi = { tur: string; seviye: string; baslik: string; mesaj: string; yol?: string | null }

/** Türetilmiş uyarılar: tükenen stok, vadesi gelen çek/senet, lisans bitişi. */
export async function uyarilariGetir(): Promise<Uyari[]> {
  const yanit = await apiIstek('/api/uyarilar')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Uyarılar alınamadı.'))
  }
  const ham = (await apiGovdeOku<UyariApi[]>(yanit)) ?? []
  return ham.map((u) => ({ Tur: u.tur, Seviye: u.seviye, Baslik: u.baslik, Mesaj: u.mesaj, Yol: u.yol ?? null }))
}
