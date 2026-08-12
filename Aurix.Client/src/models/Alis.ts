/** Alış belgesi UI modelleri — durum: Taslak / Tamamlandi / Iptal. */

export const ALIS_DURUMLARI = [
  { deger: 'Taslak', etiket: 'Taslak' },
  { deger: 'Tamamlandi', etiket: 'Tamamlandı' },
  { deger: 'Iptal', etiket: 'İptal' },
] as const

export type AlisDurum = (typeof ALIS_DURUMLARI)[number]['deger']

export const PARA_BIRIMLERI = ['TRY', 'USD', 'EUR'] as const

export type AlisListe = {
  Id: number
  AlisNo: string
  AlisTarihi: string
  SubeId: number
  SubeAdi?: string | null
  CariId?: number | null
  CariAdi?: string | null
  GenelToplam: number
  ParaBirimi: string
  Durum: string
  OlusturanKullaniciId: number
}

export type AlisKalem = {
  Id: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  BirimFiyat: number
  IndirimTutari: number
  KdvOrani?: number | null
  SatirToplami: number
  SiraNo: number
}

export type AlisOdeme = {
  Id: number
  OdemeTipi: string
  KasaId: number
  KasaAdi?: string | null
  Tutar: number
  ParaBirimi: string
  Aciklama: string
}

export type Alis = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  AlisNo: string
  CariId?: number | null
  CariAdi?: string | null
  AlisTarihi: string
  AraToplam: number
  IndirimTutari: number
  GenelToplam: number
  ParaBirimi: string
  Aciklama: string
  Durum: string
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
  Kalemler: AlisKalem[]
  Odemeler: AlisOdeme[]
}

export type AlisKalemOlustur = {
  UrunId: number
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  BirimFiyat: number
  IndirimTutari: number
  KdvOrani?: number | null
}

export type AlisOdemeOlustur = {
  OdemeTipi: string
  KasaId: number
  Tutar: number
  Aciklama?: string | null
}

export type AlisOlustur = {
  SubeId: number
  CariId?: number | null
  AlisTarihi: string
  ParaBirimi: string
  IndirimTutari: number
  Aciklama?: string | null
  Tamamla: boolean
  Kalemler: AlisKalemOlustur[]
  Odemeler: AlisOdemeOlustur[]
}

export type AlisGuncelle = {
  CariId?: number | null
  AlisTarihi: string
  IndirimTutari: number
  Aciklama?: string | null
  Kalemler: AlisKalemOlustur[]
  Odemeler: AlisOdemeOlustur[]
}

export function alisDurumEtiket(durum: string): string {
  return ALIS_DURUMLARI.find((d) => d.deger === durum)?.etiket ?? durum
}

export function alisTaslakMi(durum: string): boolean {
  return durum === 'Taslak'
}

export function alisTamamlandiMi(durum: string): boolean {
  return durum === 'Tamamlandi'
}

/** Satır tutarı (görüntüleme) — miktar × birim fiyat − satır indirimi. */
export function alisKalemSatirToplami(
  miktar: number,
  birimFiyat: number,
  indirimTutari: number,
): number {
  return Math.max(0, miktar * birimFiyat - indirimTutari)
}
