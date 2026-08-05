import type { HataLog, HataLogFiltre } from '../models/HataLog'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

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

function filtreQuery(filtre: HataLogFiltre, sayfa = 1, sayfaBoyutu = 100): string {
  return sayfalamaQuery({
    sayfa,
    sayfaBoyutu,
    baslangicTarihi: filtre.BaslangicTarihi,
    bitisTarihi: filtre.BitisTarihi,
    firmaId: filtre.FirmaId !== undefined && filtre.FirmaId !== '' ? filtre.FirmaId : undefined,
    hataKodu: filtre.HataKodu?.trim(),
    durum: filtre.Durum?.trim(),
  })
}

export async function hataLoglariGetir(
  filtre: HataLogFiltre = {},
  sayfaBoyutu = 100,
): Promise<HataLog[]> {
  const yanit = await apiIstek(`/api/hata-loglari?${filtreQuery(filtre, 1, sayfaBoyutu)}`)
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Hata logları alınamadı.'))
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<HataLogApi>(ham as never).veriler.map(cevir)
}

export async function hataLogDetayGetir(id: string): Promise<HataLog> {
  const yanit = await apiIstek(`/api/hata-loglari/${id}`)
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Hata detayı alınamadı.'))
  }
  return cevir((await apiGovdeOku<HataLogApi>(yanit)))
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
  return cevir((await apiGovdeOku<HataLogApi>(yanit)))
}
