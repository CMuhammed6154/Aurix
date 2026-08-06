/** Cari UI modelleri (PascalCase — ekran tarafı). */

export type CariListe = {
  Id: number
  CariKodu: string
  Unvan: string
  CariTipi: string
  Telefon: string
  VergiNumarasi: string
  AktifMi: boolean
}

export type Cari = {
  Id: number
  FirmaId: number
  CariKodu: string
  Unvan: string
  CariTipi: string
  VergiDairesi: string
  VergiNumarasi: string
  Telefon: string
  Email: string
  Aciklama: string
  AktifMi: boolean
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncelleyenKullaniciId?: number | null
  GuncellemeTarihi?: string | null
}

export type CariAdres = {
  Id: number
  CariId: number
  AdresTipi: string
  Adres: string
  Il: string
  Ilce: string
  VarsayilanMi: boolean
}

export type CariYetkili = {
  Id: number
  CariId: number
  AdSoyad: string
  Telefon: string
  Email: string
  Aciklama: string
}

export type CariDetay = {
  Cari: Cari
  Adresler: CariAdres[]
  Yetkililer: CariYetkili[]
}

export type CariHareket = {
  Id: number
  FirmaId: number
  SubeId: number
  CariId: number
  HareketTarihi: string
  HareketTipi: string
  Aciklama: string
  Borc: number
  Alacak: number
  KaynakTipi: string
  KaynakId?: number | null
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
}

export type CariOlustur = {
  CariKodu: string
  Unvan: string
  CariTipi: string
  VergiDairesi?: string
  VergiNumarasi?: string
  Telefon?: string
  Email?: string
  Aciklama?: string
}

export type CariGuncelle = CariOlustur

export type CariAdresOlustur = {
  AdresTipi: string
  Adres?: string
  Il?: string
  Ilce?: string
  VarsayilanMi?: boolean
}

export type CariYetkiliOlustur = {
  AdSoyad: string
  Telefon?: string
  Email?: string
  Aciklama?: string
}

export const CARI_TIPLERI = [
  { deger: 'Musteri', etiket: 'Müşteri' },
  { deger: 'Tedarikci', etiket: 'Tedarikçi' },
  { deger: 'HerIkisi', etiket: 'Müşteri + Tedarikçi' },
] as const

export const CARI_ADRES_TIPLERI = [
  { deger: 'Fatura', etiket: 'Fatura' },
  { deger: 'Sevk', etiket: 'Sevk' },
  { deger: 'Diger', etiket: 'Diğer' },
] as const

export const CARI_HAREKET_TIPLERI = [
  { deger: 'Borc', etiket: 'Borç' },
  { deger: 'Alacak', etiket: 'Alacak' },
  { deger: 'Acilis', etiket: 'Açılış' },
  { deger: 'Odeme', etiket: 'Ödeme' },
  { deger: 'Tahsilat', etiket: 'Tahsilat' },
] as const

export function cariTipEtiket(tip: string): string {
  return CARI_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip
}
