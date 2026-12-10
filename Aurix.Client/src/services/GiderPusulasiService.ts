import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

export type GiderPusulasi = {
  Id: number
  SubeId: number
  BelgeNo: string
  Tarih: string
  SahisAdi: string
  TcKimlikNo: string
  Adres: string
  Telefon: string
  MalHizmet: string
  BrutTutar: number
  StopajOrani: number
  StopajTutari: number
  NetTutar: number
  ParaBirimi: string
  KasaId: number | null
  Durum: string
  Aciklama: string
  OlusturmaTarihi: string
}

export type GiderPusulasiOlustur = {
  Tarih: string
  SahisAdi: string
  TcKimlikNo: string
  Adres: string
  Telefon: string
  MalHizmet: string
  BrutTutar: number
  StopajOrani: number
  KasaId: number | null
  Aciklama: string
}

type Sayfa<T> = { Veriler: T[]; ToplamKayit: number; Sayfa: number; ToplamSayfa: number }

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

async function oku<T>(yanit: Response, hataMesaji: string): Promise<T> {
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, hataMesaji))
  return pascal<T>(await apiGovdeOku(yanit))
}

export async function giderPusulasiListele(f: {
  durum?: string
  arama?: string
  baslangic?: string
  bitis?: string
}): Promise<Sayfa<GiderPusulasi>> {
  const q = new URLSearchParams()
  for (const [k, v] of Object.entries({ ...f, sayfaBoyutu: 100 })) {
    if (v !== undefined && v !== '') q.set(k, String(v))
  }
  const y = await apiIstek(`/api/gider-pusulasi?${q.toString()}`)
  return oku(y, 'Gider pusulası listesi alınamadı.')
}

export async function giderPusulasiOlustur(dto: GiderPusulasiOlustur): Promise<GiderPusulasi> {
  const govde: Record<string, unknown> = {}
  for (const [k, v] of Object.entries(dto)) govde[k.charAt(0).toLowerCase() + k.slice(1)] = v
  const y = await apiIstek('/api/gider-pusulasi', { method: 'POST', body: JSON.stringify(govde) })
  return oku(y, 'Gider pusulası kaydedilemedi.')
}

export async function giderPusulasiIptal(id: number): Promise<GiderPusulasi> {
  const y = await apiIstek(`/api/gider-pusulasi/${id}/iptal`, { method: 'POST' })
  return oku(y, 'Gider pusulası iptal edilemedi.')
}
