import type { HataLog, HataLogFiltre } from '../models/HataLog'
import { apiIstek } from './apiIstemci'

type HataLogApi = {
  id?: string
  Id?: string
  firmaId?: number | null
  FirmaId?: number | null
  firmaAdi?: string | null
  FirmaAdi?: string | null
  kullaniciId?: number | null
  KullaniciId?: number | null
  hataKodu?: string
  HataKodu?: string
  hataMesaji?: string
  HataMesaji?: string
  stackTrace?: string | null
  StackTrace?: string | null
  requestUrl?: string
  RequestUrl?: string
  httpMethod?: string
  HttpMethod?: string
  ipAdresi?: string
  IpAdresi?: string
  olusturmaTarihi?: string
  OlusturmaTarihi?: string
  durum?: string
  Durum?: string
}

function cevir(k: HataLogApi): HataLog {
  return {
    Id: String(k.id ?? k.Id ?? ''),
    FirmaId: k.firmaId ?? k.FirmaId ?? null,
    FirmaAdi: k.firmaAdi ?? k.FirmaAdi ?? null,
    KullaniciId: k.kullaniciId ?? k.KullaniciId ?? null,
    HataKodu: k.hataKodu ?? k.HataKodu ?? '',
    HataMesaji: k.hataMesaji ?? k.HataMesaji ?? '',
    StackTrace: k.stackTrace ?? k.StackTrace ?? null,
    RequestUrl: k.requestUrl ?? k.RequestUrl ?? '',
    HttpMethod: k.httpMethod ?? k.HttpMethod ?? '',
    IpAdresi: k.ipAdresi ?? k.IpAdresi ?? '',
    OlusturmaTarihi: k.olusturmaTarihi ?? k.OlusturmaTarihi ?? '',
    Durum: k.durum ?? k.Durum ?? 'Yeni',
  }
}

async function hataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = await yanit.text()
    if (!metin.trim()) return varsayilan
    try {
      const json = JSON.parse(metin) as { mesaj?: string; Mesaj?: string }
      return json.mesaj || json.Mesaj || metin
    } catch {
      return metin
    }
  } catch {
    return varsayilan
  }
}

function filtreQuery(filtre: HataLogFiltre, adet = 200): string {
  const params = new URLSearchParams()
  params.set('adet', String(adet))
  if (filtre.BaslangicTarihi) params.set('baslangicTarihi', filtre.BaslangicTarihi)
  if (filtre.BitisTarihi) params.set('bitisTarihi', filtre.BitisTarihi)
  if (filtre.FirmaId !== undefined && filtre.FirmaId !== '') {
    params.set('firmaId', String(filtre.FirmaId))
  }
  if (filtre.HataKodu?.trim()) params.set('hataKodu', filtre.HataKodu.trim())
  if (filtre.Durum?.trim()) params.set('durum', filtre.Durum.trim())
  return params.toString()
}

export async function hataLoglariGetir(
  filtre: HataLogFiltre = {},
  adet = 200,
): Promise<HataLog[]> {
  const yanit = await apiIstek(`/api/hata-loglari?${filtreQuery(filtre, adet)}`)
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Hata logları alınamadı.'))
  }
  return ((await yanit.json()) as HataLogApi[]).map(cevir)
}

export async function hataLogDetayGetir(id: string): Promise<HataLog> {
  const yanit = await apiIstek(`/api/hata-loglari/${id}`)
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Hata detayı alınamadı.'))
  }
  return cevir((await yanit.json()) as HataLogApi)
}

export async function hataLogDurumGuncelle(id: string, durum: string): Promise<HataLog> {
  const yanit = await apiIstek(`/api/hata-loglari/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ durum }),
  })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Durum güncellenemedi.'))
  }
  return cevir((await yanit.json()) as HataLogApi)
}
