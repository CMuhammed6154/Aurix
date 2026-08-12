/** Altın / döviz kur UI modelleri. */

export const KUR_TURLERI = [
  { deger: 'Doviz', etiket: 'Döviz' },
  { deger: 'Altin', etiket: 'Altın' },
] as const

export const KUR_KAYNAKLARI = [
  { deger: 'Manuel', etiket: 'Manuel' },
  { deger: 'Api', etiket: 'API' },
  { deger: 'Sistem', etiket: 'Sistem' },
] as const

export const KUR_PARA_ONERILEN = ['TRY', 'USD', 'EUR', 'GBP'] as const

export const KUR_KOD_ONERILEN = {
  Doviz: ['USD', 'EUR', 'GBP'],
  Altin: ['HAS', 'A24', 'A22', 'A18', 'A14'],
} as const

export type KurListe = {
  Id: number
  KurTuru: string
  Kod: string
  Ad: string
  Alis: number
  Satis: number
  ParaBirimi: string
  Tarih: string
  Kaynak: string
  AktifMi: boolean
  OlusturmaTarihi: string
  OlusturanKullaniciAd?: string | null
}

export type KurDetay = KurListe & {
  FirmaId: number
  AyarId?: number | null
  AyarAd?: string | null
  OlusturanKullaniciId?: number | null
}

export type KurOlusturIstek = {
  KurTuru: string
  Kod: string
  Ad: string
  Alis: number
  Satis: number
  ParaBirimi: string
  Tarih: string
  Kaynak?: string
  AyarId?: number | null
}

export type KurRevizyonIstek = {
  Alis: number
  Satis: number
  Tarih?: string
  Ad?: string
  ParaBirimi?: string
  Kaynak?: string
}

export function kurTuruEtiket(tur: string): string {
  return KUR_TURLERI.find((t) => t.deger === tur)?.etiket ?? tur
}

export function kurKaynakEtiket(kaynak: string): string {
  return KUR_KAYNAKLARI.find((k) => k.deger === kaynak)?.etiket ?? kaynak
}
