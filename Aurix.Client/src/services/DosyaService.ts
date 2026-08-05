import type { DosyaBilgisi, DosyaTuru } from '../models/DosyaBilgisi'
import { API_TABAN_ADRESI } from './apiAyarlari'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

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

const INDIR_YOLU = /\/api\/dosyalar\/([0-9a-fA-F-]{36})\/indir(?:\?|$)/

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
    ErisimUrl: kayit.erisimUrl || `/api/dosyalar/${kayit.id}/indir`,
  }
}

/** API indirme yolu (Authorization gerekir; img src için blob kullanın). */
export function tamErisimUrl(erisimUrl: string): string {
  if (!erisimUrl) return ''
  if (/^https?:\/\//i.test(erisimUrl)) return erisimUrl
  const yol = erisimUrl.startsWith('/') ? erisimUrl : `/${erisimUrl}`
  return `${API_TABAN_ADRESI}${yol}`
}

/** Yetkili indirme ile blob URL üretir (önizleme). Object URL'i revoke etmeyi unutmayın. */
export async function dosyaOnizlemeBlobUrlAl(erisimUrl: string): Promise<string | null> {
  if (!erisimUrl) return null

  const eslesme = erisimUrl.match(INDIR_YOLU)
  if (eslesme) {
    const yanit = await apiIstek(`/api/dosyalar/${eslesme[1]}/indir`)
    if (!yanit.ok) return null
    const blob = await yanit.blob()
    return URL.createObjectURL(blob)
  }

  // Eski /uploads statik adresleri artık public değil; önizlenemez
  if (erisimUrl.includes('/uploads/')) {
    return null
  }

  return tamErisimUrl(erisimUrl)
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

  return dosyayaCevir((await apiGovdeOku<DosyaApiYaniti>(yanit)))
}

export async function dosyaGetir(id: string): Promise<DosyaBilgisi> {
  const yanit = await apiIstek(`/api/dosyalar/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Dosya bilgisi alınamadı.'))
  }

  return dosyayaCevir((await apiGovdeOku<DosyaApiYaniti>(yanit)))
}

export async function dosyaSil(id: string): Promise<void> {
  const yanit = await apiIstek(`/api/dosyalar/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Dosya silinemedi.'))
  }
}
