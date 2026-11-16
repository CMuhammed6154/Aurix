import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

export type RaporFiltre = {
  donem?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  subeId?: number
  cariId?: number
  kullaniciId?: number
  kasaId?: number
  urunId?: number
  durum?: string
  paraBirimi?: string
  hareketTipi?: string
  sayfa?: number
  sayfaBoyutu?: number
}

export type RaporOzet = {
  BugunSatisToplam: number
  BugunSatisAdet: number
  BugunAlisToplam: number
  BugunAlisAdet: number
  BugunTahsilat: number
  BugunOdeme: number
  KasaToplamBakiye: number
  CariSayisi: number
  UrunSayisi: number
  SifirStokluUrunSayisi: number
  AcikTamirSayisi: number
  Son7GunSatis: { Tarih: string; Tutar: number; Adet: number }[]
  Son7GunAlis: { Tarih: string; Tutar: number; Adet: number }[]
}

function camelOzet(a: Record<string, unknown>): RaporOzet {
  const seri = (x: unknown) =>
    ((x as { tarih?: string; Tarih?: string; tutar?: number; Tutar?: number; adet?: number; Adet?: number }[]) ?? []).map(
      (s) => ({
        Tarih: s.tarih ?? s.Tarih ?? '',
        Tutar: s.tutar ?? s.Tutar ?? 0,
        Adet: s.adet ?? s.Adet ?? 0,
      }),
    )
  return {
    BugunSatisToplam: Number(a.bugunSatisToplam ?? a.BugunSatisToplam ?? 0),
    BugunSatisAdet: Number(a.bugunSatisAdet ?? a.BugunSatisAdet ?? 0),
    BugunAlisToplam: Number(a.bugunAlisToplam ?? a.BugunAlisToplam ?? 0),
    BugunAlisAdet: Number(a.bugunAlisAdet ?? a.BugunAlisAdet ?? 0),
    BugunTahsilat: Number(a.bugunTahsilat ?? a.BugunTahsilat ?? 0),
    BugunOdeme: Number(a.bugunOdeme ?? a.BugunOdeme ?? 0),
    KasaToplamBakiye: Number(a.kasaToplamBakiye ?? a.KasaToplamBakiye ?? 0),
    CariSayisi: Number(a.cariSayisi ?? a.CariSayisi ?? 0),
    UrunSayisi: Number(a.urunSayisi ?? a.UrunSayisi ?? 0),
    SifirStokluUrunSayisi: Number(a.sifirStokluUrunSayisi ?? a.SifirStokluUrunSayisi ?? 0),
    AcikTamirSayisi: Number(a.acikTamirSayisi ?? a.AcikTamirSayisi ?? 0),
    Son7GunSatis: seri(a.son7GunSatis ?? a.Son7GunSatis),
    Son7GunAlis: seri(a.son7GunAlis ?? a.Son7GunAlis),
  }
}

function q(filtre: RaporFiltre): string {
  return sayfalamaQuery(filtre as Record<string, string | number | boolean | undefined | null>)
}

export async function raporOzetGetir(): Promise<RaporOzet> {
  const yanit = await apiIstek('/api/rapor/ozet')
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Özet alınamadı.'))
  return camelOzet((await apiGovdeOku(yanit)) as Record<string, unknown>)
}

export async function raporGetir<T>(yol: string, filtre: RaporFiltre): Promise<T> {
  const yanit = await apiIstek(`/api/rapor/${yol}?${q(filtre)}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Rapor alınamadı.'))
  return apiGovdeOku<T>(yanit)
}

export function raporSayfaOku<T>(veri: unknown) {
  return sayfalamaOku<T>(veri as never)
}

/**
 * Sunucu taraflı dışa aktarma (C-17): mevcut filtrelerle TÜM eşleşen kayıtları CSV/XLSX/PDF
 * olarak indirir (ekrandaki sayfalanmış veriyle sınırlı değildir). `yol` örn. "satis/export".
 */
export async function raporDisaAktar(
  yol: string,
  filtre: RaporFiltre,
  format: 'csv' | 'xlsx' | 'pdf',
): Promise<void> {
  const yanit = await apiIstek(`/api/rapor/${yol}?${q(filtre)}&format=${format}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rapor dışa aktarılamadı.'))
  }

  const blob = await yanit.blob()
  const dagitim = yanit.headers.get('Content-Disposition') ?? ''
  const eslesme = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(dagitim)
  const dosyaAdi = eslesme?.[1] ? decodeURIComponent(eslesme[1]) : `rapor.${format}`

  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = dosyaAdi
  a.click()
  URL.revokeObjectURL(url)
}

/** Basit CSV indirme (kütüphanesiz). Boş satırda dosya üretmez. */
export function csvIndir(dosyaAdi: string, basliklar: string[], satirlar: (string | number)[][]) {
  if (!satirlar || satirlar.length === 0) return
  const kacis = (v: string | number) => {
    const s = String(v ?? '')
    if (s.includes(';') || s.includes('"') || s.includes('\n')) {
      return `"${s.replace(/"/g, '""')}"`
    }
    return s
  }
  const govde = [basliklar.map(kacis).join(';'), ...satirlar.map((r) => r.map(kacis).join(';'))].join(
    '\n',
  )
  const blob = new Blob(['\uFEFF' + govde], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = dosyaAdi.endsWith('.csv') ? dosyaAdi : `${dosyaAdi}.csv`
  a.click()
  URL.revokeObjectURL(url)
}
