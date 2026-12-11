import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

export const KONSINYE_YON_ETIKET: Record<string, string> = {
  Verilen: 'Verilen',
  Alinan: 'Alınan',
}

export const KONSINYE_DURUM_ETIKET: Record<string, string> = {
  Acik: 'Açık',
  KismiKapali: 'Kısmi kapalı',
  Kapali: 'Kapalı',
  Iptal: 'İptal',
}

export type KonsinyeListe = {
  Id: number
  SubeId: number
  SubeAdi: string | null
  KonsinyeNo: string
  Yon: string
  CariId: number
  CariAdi: string | null
  Tarih: string
  VadeTarihi: string | null
  Durum: string
  Aciklama: string
  KalemSayisi: number
  ToplamMiktar: number
  SatilanMiktar: number
  IadeMiktar: number
  KalanMiktar: number
}

export type KonsinyeKalem = {
  Id: number
  UrunId: number
  UrunNo: string | null
  UrunAdi: string | null
  Miktar: number
  SatilanMiktar: number
  IadeMiktar: number
  KalanMiktar: number
  BirimGram: number | null
  BirimHasGram: number | null
}

export type KonsinyeDetay = {
  Konsinye: KonsinyeListe
  Kalemler: KonsinyeKalem[]
}

export type KonsinyeOlustur = {
  Yon: string
  CariId: number
  Tarih: string | null
  VadeTarihi: string | null
  Aciklama: string
  Kalemler: { UrunId: number; Miktar: number }[]
}

type Sayfa<T> = { Veriler: T[]; ToplamKayit: number; Sayfa: number; ToplamSayfa: number }

function donustur(deger: unknown, buyuk: boolean): unknown {
  if (Array.isArray(deger)) return deger.map((d) => donustur(d, buyuk))
  if (deger && typeof deger === 'object') {
    const sonuc: Record<string, unknown> = {}
    for (const [k, v] of Object.entries(deger as Record<string, unknown>)) {
      const ad = buyuk ? k.charAt(0).toUpperCase() + k.slice(1) : k.charAt(0).toLowerCase() + k.slice(1)
      sonuc[ad] = donustur(v, buyuk)
    }
    return sonuc
  }
  return deger
}

async function oku<T>(yanit: Response, hataMesaji: string): Promise<T> {
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, hataMesaji))
  return donustur(await apiGovdeOku(yanit), true) as T
}

function govde(dto: unknown): string {
  return JSON.stringify(donustur(dto, false))
}

export async function konsinyeListele(f: {
  yon?: string
  durum?: string
  arama?: string
}): Promise<Sayfa<KonsinyeListe>> {
  const q = new URLSearchParams()
  for (const [k, v] of Object.entries({ ...f, sayfaBoyutu: 100 })) {
    if (v !== undefined && v !== '') q.set(k, String(v))
  }
  const y = await apiIstek(`/api/konsinye?${q.toString()}`)
  return oku(y, 'Konsinye listesi alınamadı.')
}

export async function konsinyeGetir(id: number): Promise<KonsinyeDetay> {
  const y = await apiIstek(`/api/konsinye/${id}`)
  return oku(y, 'Konsinye alınamadı.')
}

export async function konsinyeOlustur(dto: KonsinyeOlustur): Promise<KonsinyeDetay> {
  const y = await apiIstek('/api/konsinye', { method: 'POST', body: govde(dto) })
  return oku(y, 'Konsinye kaydedilemedi.')
}

export async function konsinyeSatis(id: number, kalemId: number, miktar: number): Promise<KonsinyeDetay> {
  const y = await apiIstek(`/api/konsinye/${id}/satis`, { method: 'POST', body: govde({ KalemId: kalemId, Miktar: miktar }) })
  return oku(y, 'Satış bildirilemedi.')
}

export async function konsinyeIade(id: number, kalemId: number, miktar: number): Promise<KonsinyeDetay> {
  const y = await apiIstek(`/api/konsinye/${id}/iade`, { method: 'POST', body: govde({ KalemId: kalemId, Miktar: miktar }) })
  return oku(y, 'İade alınamadı.')
}

export async function konsinyeIptal(id: number): Promise<KonsinyeDetay> {
  const y = await apiIstek(`/api/konsinye/${id}/iptal`, { method: 'POST' })
  return oku(y, 'Konsinye iptal edilemedi.')
}
