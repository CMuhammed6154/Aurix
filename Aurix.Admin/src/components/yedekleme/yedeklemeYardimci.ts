import type { YedeklemeAyarKaydet } from '../../models/YedeklemeAyar'
import type { YedekFiltre } from '../../models/YedekKayit'

export const bosYedekFiltre: YedekFiltre = { FirmaId: '', Durum: '' }

export const YedekDurumlari = [
  { value: '', label: 'Tümü' },
  { value: 'Tamamlandi', label: 'Tamamlandı' },
  { value: 'DevamEdiyor', label: 'Devam ediyor' },
  { value: 'Hata', label: 'Hata' },
  { value: 'Bekliyor', label: 'Bekliyor' },
]

export const YedekPeriyotlari = [
  { value: 'Gunluk', label: 'Günlük' },
  { value: 'Haftalik', label: 'Haftalık' },
  { value: 'Aylik', label: 'Aylık' },
]

export const bosAyarForm: YedeklemeAyarKaydet = {
  FirmaId: null,
  AktifMi: true,
  YedeklemePeriyodu: 'Gunluk',
  CalismaSaati: '03:00',
  SaklamaGunSayisi: 30,
}

export function yedekDurumEtiket(durum: string): string {
  return YedekDurumlari.find((d) => d.value === durum)?.label || durum
}

export function yedekDurumRozet(durum: string): 'success' | 'warning' | 'danger' | 'neutral' {
  switch (durum) {
    case 'Tamamlandi':
      return 'success'
    case 'DevamEdiyor':
    case 'Bekliyor':
      return 'warning'
    case 'Hata':
      return 'danger'
    default:
      return 'neutral'
  }
}

export function yedekBoyutGoster(bayt: number): string {
  if (bayt <= 0) return '—'
  if (bayt < 1024) return `${bayt} B`
  if (bayt < 1024 * 1024) return `${(bayt / 1024).toFixed(1)} KB`
  return `${(bayt / (1024 * 1024)).toFixed(2)} MB`
}

export function yedekPeriyotEtiket(p: string): string {
  return YedekPeriyotlari.find((x) => x.value === p)?.label || p
}
