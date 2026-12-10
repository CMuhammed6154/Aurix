import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import type {
  CekSenet,
  CekSenetOlustur,
  SiparisEmanet,
  SiparisEmanetOlustur,
  StokSayimDetay,
  StokSayimListe,
} from '../models/Takip'

/** API camelCase → istemci PascalCase (özyinelemeli). */
function pascal<T>(deger: unknown): T {
  if (Array.isArray(deger)) return deger.map((d) => pascal(d)) as T
  if (deger && typeof deger === 'object') {
    const sonuc: Record<string, unknown> = {}
    for (const [k, v] of Object.entries(deger as Record<string, unknown>)) {
      sonuc[k.charAt(0).toUpperCase() + k.slice(1)] = pascal(v)
    }
    return sonuc as T
  }
  return deger as T
}

/** İstemci PascalCase → API camelCase (düz nesne). */
function camel(nesne: Record<string, unknown>): Record<string, unknown> {
  const sonuc: Record<string, unknown> = {}
  for (const [k, v] of Object.entries(nesne)) {
    sonuc[k.charAt(0).toLowerCase() + k.slice(1)] = v
  }
  return sonuc
}

async function oku<T>(yanit: Response, hataMesaji: string): Promise<T> {
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, hataMesaji))
  return pascal<T>(await apiGovdeOku(yanit))
}

function sorgu(p: Record<string, string | number | null | undefined>): string {
  const q = new URLSearchParams()
  for (const [k, v] of Object.entries(p)) {
    if (v !== null && v !== undefined && v !== '') q.set(k, String(v))
  }
  return q.toString()
}

type Sayfa<T> = { Veriler: T[]; ToplamKayit: number; Sayfa: number; ToplamSayfa: number }

// -------- Çek / Senet --------
export async function cekSenetListele(f: {
  durum?: string
  yon?: string
  arama?: string
  vadeBitis?: string
  sayfa?: number
}): Promise<Sayfa<CekSenet>> {
  const y = await apiIstek(`/api/cek-senet?${sorgu({ ...f, sayfaBoyutu: 50 })}`)
  return oku(y, 'Çek/senet listesi alınamadı.')
}

export async function cekSenetOlustur(dto: CekSenetOlustur): Promise<CekSenet> {
  const y = await apiIstek('/api/cek-senet', { method: 'POST', body: JSON.stringify(camel({ ...dto })) })
  return oku(y, 'Çek/senet kaydedilemedi.')
}

export type CekSenetTaksitPlani = {
  Tur: string
  Yon: string
  BelgeNoOnEki: string
  CariId: number | null
  ToplamTutar: number
  TaksitSayisi: number
  IlkVadeTarihi: string
  AralikAy: number
  BankaAdi: string
  Aciklama: string
}

export async function cekSenetTaksitPlaniOlustur(dto: CekSenetTaksitPlani): Promise<CekSenet[]> {
  const y = await apiIstek('/api/cek-senet/taksit-plani', { method: 'POST', body: JSON.stringify(camel({ ...dto })) })
  return oku(y, 'Taksit planı oluşturulamadı.')
}

export async function cekSenetDurum(id: number, durum: string, kasaId?: number | null): Promise<CekSenet> {
  const y = await apiIstek(`/api/cek-senet/${id}/durum`, {
    method: 'POST',
    body: JSON.stringify({ durum, kasaId: kasaId ?? null }),
  })
  return oku(y, 'Durum güncellenemedi.')
}

// -------- Sipariş / Emanet --------
export async function siparisEmanetListele(f: {
  tur?: string
  durum?: string
  arama?: string
  sayfa?: number
}): Promise<Sayfa<SiparisEmanet>> {
  const y = await apiIstek(`/api/siparis-emanet?${sorgu({ ...f, sayfaBoyutu: 50 })}`)
  return oku(y, 'Liste alınamadı.')
}

export async function siparisEmanetOlustur(dto: SiparisEmanetOlustur): Promise<SiparisEmanet> {
  const y = await apiIstek('/api/siparis-emanet', { method: 'POST', body: JSON.stringify(camel({ ...dto })) })
  return oku(y, 'Kayıt oluşturulamadı.')
}

export async function siparisEmanetDurum(id: number, durum: string): Promise<SiparisEmanet> {
  const y = await apiIstek(`/api/siparis-emanet/${id}/durum`, {
    method: 'POST',
    body: JSON.stringify({ durum }),
  })
  return oku(y, 'Durum güncellenemedi.')
}

// -------- Stok Sayımı --------
export async function stokSayimListele(): Promise<StokSayimListe[]> {
  const y = await apiIstek('/api/stok-sayim')
  return oku(y, 'Sayımlar alınamadı.')
}

export async function stokSayimGetir(id: number): Promise<StokSayimDetay> {
  const y = await apiIstek(`/api/stok-sayim/${id}`)
  return oku(y, 'Sayım alınamadı.')
}

export async function stokSayimBaslat(aciklama: string): Promise<StokSayimDetay> {
  const y = await apiIstek('/api/stok-sayim', { method: 'POST', body: JSON.stringify({ aciklama }) })
  return oku(y, 'Sayım başlatılamadı.')
}

export async function stokSayimKalemKaydet(
  id: number,
  kalemler: { UrunId: number; SayilanMiktar: number | null }[],
): Promise<StokSayimDetay> {
  const y = await apiIstek(`/api/stok-sayim/${id}/kalemler`, {
    method: 'PUT',
    body: JSON.stringify({
      kalemler: kalemler.map((k) => ({ urunId: k.UrunId, sayilanMiktar: k.SayilanMiktar })),
    }),
  })
  return oku(y, 'Sayım kaydedilemedi.')
}

export async function stokSayimDurum(id: number, durum: 'Tamamlandi' | 'Iptal'): Promise<StokSayimDetay> {
  const y = await apiIstek(`/api/stok-sayim/${id}/durum`, { method: 'POST', body: JSON.stringify({ durum }) })
  return oku(y, 'Durum güncellenemedi.')
}
