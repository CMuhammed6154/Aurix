import { useCallback, useMemo, useState } from 'react'
import type { RaporFiltre } from '../services/RaporService'

/** Table EmptyState — rapor listeleri. */
export const RAPOR_BOS_BASLIK = 'Bu tarih aralığında kayıt bulunamadı.'
export const RAPOR_BOS_ACIKLAMA = 'Filtreleri değiştirip yeniden sorgulayın.'

/** Hata varken boş tablo — “veri yok” ile karışmasın. */
export const RAPOR_HATA_TABLO_BASLIK = 'Rapor yüklenemedi'
export const RAPOR_HATA_TABLO_ACIKLAMA =
  'Bu bir boş sonuç değil. Yukarıdaki hata mesajını kontrol edip yeniden deneyin.'

/**
 * Özel dönem tarih doğrulaması (RaporKurallari.OzelAralik ile aynı mesajlar).
 * Geçerliyse null döner.
 */
export function raporOzelTarihDogrula(
  donem: string,
  baslangicTarihi: string,
  bitisTarihi: string,
): string | null {
  if (donem !== 'Ozel') return null
  if (!baslangicTarihi.trim() || !bitisTarihi.trim()) {
    return 'Özel dönem için başlangıç ve bitiş tarihi zorunludur.'
  }
  if (bitisTarihi < baslangicTarihi) {
    return 'Bitiş tarihi başlangıçtan önce olamaz.'
  }
  return null
}

export function useRaporFiltre(varsayilanDonem = 'BuAy') {
  const [donem, setDonem] = useState(varsayilanDonem)
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [subeId, setSubeId] = useState<number | ''>('')
  const [sayfa, setSayfa] = useState(1)
  const [tetik, setTetik] = useState(0)

  const aktifFiltre = useMemo(() => {
    let n = 0
    if (donem && donem !== 'BuAy') n++
    if (donem === 'Ozel' && (baslangicTarihi || bitisTarihi)) n++
    if (subeId !== '') n++
    return n
  }, [donem, baslangicTarihi, bitisTarihi, subeId])

  const filtre: RaporFiltre = useMemo(
    () => ({
      donem,
      baslangicTarihi: donem === 'Ozel' && baslangicTarihi ? baslangicTarihi : undefined,
      bitisTarihi: donem === 'Ozel' && bitisTarihi ? bitisTarihi : undefined,
      subeId: subeId === '' ? undefined : subeId,
      sayfa,
      sayfaBoyutu: 20,
    }),
    [donem, baslangicTarihi, bitisTarihi, subeId, sayfa],
  )

  const temizle = useCallback(() => {
    setDonem(varsayilanDonem)
    setBaslangicTarihi('')
    setBitisTarihi('')
    setSubeId('')
    setSayfa(1)
    setTetik((t) => t + 1)
  }, [varsayilanDonem])

  const sorgula = useCallback(() => {
    setSayfa(1)
    setTetik((t) => t + 1)
  }, [])

  return {
    donem,
    setDonem,
    baslangicTarihi,
    setBaslangicTarihi,
    bitisTarihi,
    setBitisTarihi,
    subeId,
    setSubeId,
    sayfa,
    setSayfa,
    tetik,
    aktifFiltre,
    filtre,
    temizle,
    sorgula,
  }
}

export function paraFormat(n: number | null | undefined): string {
  return Number(n ?? 0).toLocaleString('tr-TR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
}

export function tarihFormat(deger: string | Date | null | undefined): string {
  if (!deger) return '—'
  try {
    const d = typeof deger === 'string' ? new Date(deger) : deger
    return new Intl.DateTimeFormat('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
    }).format(d)
  } catch {
    return String(deger)
  }
}

/** camelCase / PascalCase alan okuma. */
export function alan<T = unknown>(obj: Record<string, unknown> | null | undefined, ...adlar: string[]): T | undefined {
  if (!obj) return undefined
  for (const a of adlar) {
    if (a in obj && obj[a] !== undefined && obj[a] !== null) return obj[a] as T
  }
  return undefined
}
