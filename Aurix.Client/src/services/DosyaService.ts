import type { DosyaBilgisi, DosyaTuru } from '../models/DosyaBilgisi'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { apiHataOku, apiIstek } from './apiIstemci'

type DosyaApiYaniti = {
  id: string
  firmaId: number
  dosyaAdi: string
  orjinalDosyaAdi: string
  dosyaYolu: string
  dosyaUzantisi: string
  dosyaBoyutu: number
  dosyaTuru: string
  mimeType: string
  yukleyenKullaniciId: number | null
  olusturmaTarihi: string
  aktifMi: boolean
  erisimUrl: string
}

function dosyayaCevir(kayit: DosyaApiYaniti): DosyaBilgisi {
  return {
    Id: kayit.id,
    FirmaId: kayit.firmaId,
    DosyaAdi: kayit.dosyaAdi,
    OrjinalDosyaAdi: kayit.orjinalDosyaAdi,
    DosyaYolu: kayit.dosyaYolu,
    DosyaUzantisi: kayit.dosyaUzantisi,
    DosyaBoyutu: kayit.dosyaBoyutu,
    DosyaTuru: kayit.dosyaTuru,
    MimeType: kayit.mimeType ?? '',
    YukleyenKullaniciId: kayit.yukleyenKullaniciId ?? null,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    AktifMi: kayit.aktifMi,
    ErisimUrl: tamErisimUrl(kayit.erisimUrl),
  }
}

/** Statik /uploads yolunu API tabanı ile birleştirir */
export function tamErisimUrl(erisimUrl: string): string {
  if (!erisimUrl) return ''
  if (/^https?:\/\//i.test(erisimUrl)) return erisimUrl
  const yol = erisimUrl.startsWith('/') ? erisimUrl : `/${erisimUrl}`
  return `${API_TABAN_ADRESI}${yol}`
}

export async function dosyaYukle(
  dosya: File,
  dosyaTuru: DosyaTuru = 'dokuman',
): Promise<DosyaBilgisi> {
  const form = new FormData()
  form.append('dosya', dosya)
  form.append('dosyaTuru', dosyaTuru)

  const yanit = await apiIstek('/api/dosyalar/yukle', {
    method: 'POST',
    body: form,
  })

  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Dosya yüklenemedi.'))
  }

  return dosyayaCevir((await yanit.json()) as DosyaApiYaniti)
}

export async function dosyaGetir(id: string): Promise<DosyaBilgisi> {
  const yanit = await apiIstek(`/api/dosyalar/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Dosya bilgisi alınamadı.'))
  }

  return dosyayaCevir((await yanit.json()) as DosyaApiYaniti)
}

export async function dosyaSil(id: string): Promise<void> {
  const yanit = await apiIstek(`/api/dosyalar/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Dosya silinemedi.'))
  }
}
