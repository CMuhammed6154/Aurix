import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

export type MasrafKategorisi = { Id: number; Kod: string; Ad: string; AktifMi: boolean }

export type Masraf = {
  Id: number
  SubeId: number
  MasrafNo: string
  Tarih: string
  MasrafKategorisiId: number
  KategoriAdi: string | null
  Tutar: number
  ParaBirimi: string
  KasaId: number | null
  CariId: number | null
  CariAdi: string | null
  Durum: string
  Aciklama: string
}

export type MasrafOlustur = {
  Tarih: string | null
  MasrafKategorisiId: number
  Tutar: number
  ParaBirimi: string
  KasaId: number | null
  CariId: number | null
  Aciklama: string
}

export type MasrafOzet = {
  MasrafKategorisiId: number
  KategoriAdi: string
  ParaBirimi: string
  Adet: number
  Toplam: number
}

type Sayfa<T> = { Veriler: T[]; ToplamKayit: number; Sayfa: number; ToplamSayfa: number }

function donustur(deger: unknown, buyuk: boolean): unknown {
  if (Array.isArray(deger)) return deger.map((d) => donustur(d, buyuk))
  if (deger && typeof deger === 'object') {
    const sonuc: Record<string, unknown> = {}
    for (const [k, v] of Object.entries(deger as Record<string, unknown>)) {
      sonuc[(buyuk ? k.charAt(0).toUpperCase() : k.charAt(0).toLowerCase()) + k.slice(1)] = donustur(v, buyuk)
    }
    return sonuc
  }
  return deger
}

async function oku<T>(yanit: Response, hata: string): Promise<T> {
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, hata))
  return donustur(await apiGovdeOku(yanit), true) as T
}

const govde = (d: unknown) => JSON.stringify(donustur(d, false))

function sorgu(f: Record<string, unknown>) {
  const q = new URLSearchParams()
  for (const [k, v] of Object.entries(f)) if (v !== undefined && v !== null && v !== '') q.set(k, String(v))
  return q.toString()
}

export async function masrafListele(f: {
  durum?: string
  kategoriId?: number | null
  arama?: string
  baslangic?: string
  bitis?: string
}): Promise<Sayfa<Masraf>> {
  const y = await apiIstek(`/api/masraf?${sorgu({ ...f, sayfaBoyutu: 100 })}`)
  return oku(y, 'Masraflar alınamadı.')
}

export async function masrafOzet(f: { baslangic?: string; bitis?: string }): Promise<MasrafOzet[]> {
  const y = await apiIstek(`/api/masraf/ozet?${sorgu(f)}`)
  return oku(y, 'Masraf özeti alınamadı.')
}

export async function masrafOlustur(dto: MasrafOlustur): Promise<Masraf> {
  const y = await apiIstek('/api/masraf', { method: 'POST', body: govde(dto) })
  return oku(y, 'Masraf kaydedilemedi.')
}

export async function masrafIptal(id: number): Promise<Masraf> {
  const y = await apiIstek(`/api/masraf/${id}/iptal`, { method: 'POST' })
  return oku(y, 'Masraf iptal edilemedi.')
}

export async function masrafKategorileriGetir(aktifMi?: boolean): Promise<MasrafKategorisi[]> {
  const y = await apiIstek(`/api/masraf/kategoriler?${sorgu({ aktifMi })}`)
  return oku(y, 'Masraf kategorileri alınamadı.')
}

export async function masrafKategorisiOlustur(dto: { Kod: string; Ad: string }): Promise<MasrafKategorisi> {
  const y = await apiIstek('/api/masraf/kategoriler', { method: 'POST', body: govde({ ...dto, AktifMi: true }) })
  return oku(y, 'Kategori eklenemedi.')
}

export async function masrafKategorisiGuncelle(
  id: number,
  dto: { Kod: string; Ad: string; AktifMi: boolean },
): Promise<MasrafKategorisi> {
  const y = await apiIstek(`/api/masraf/kategoriler/${id}`, { method: 'PUT', body: govde(dto) })
  return oku(y, 'Kategori güncellenemedi.')
}
