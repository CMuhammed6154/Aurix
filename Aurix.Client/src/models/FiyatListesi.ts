/** Fiyat listesi UI modelleri (C7). */

export const FIYATLANDIRMA_YONTEMLERI = [
  { deger: 'Otomatik', etiket: 'Güncel altın kuruna göre' },
  { deger: 'MaliyetYuzdeKar', etiket: 'Maliyet üzerine yüzde kâr' },
  { deger: 'MaliyetSabitKar', etiket: 'Maliyet üzerine sabit tutar' },
  { deger: 'Sabit', etiket: 'Sabit satış fiyatı' },
  { deger: 'Manuel', etiket: 'Manuel (belge üzerinde girilir)' },
] as const

export type FiyatlandirmaYontemi = (typeof FIYATLANDIRMA_YONTEMLERI)[number]['deger']

export function fiyatlandirmaYontemiEtiket(yontem: string): string {
  return FIYATLANDIRMA_YONTEMLERI.find((y) => y.deger === yontem)?.etiket ?? yontem
}

/** Seçilen yöntemde "Değer" alanının ne anlama geldiğini kısaca açıklar (form yardım metni). */
export function fiyatlandirmaDegeriAciklama(yontem: string): string {
  switch (yontem) {
    case 'Sabit':
      return 'Satış fiyatı (TRY)'
    case 'MaliyetYuzdeKar':
      return 'Kâr oranı (%)'
    case 'MaliyetSabitKar':
      return 'Kâr tutarı (TRY)'
    default:
      return ''
  }
}

export function fiyatlandirmaDegeriGerekliMi(yontem: string): boolean {
  return yontem === 'Sabit' || yontem === 'MaliyetYuzdeKar' || yontem === 'MaliyetSabitKar'
}

export type FiyatListesi = {
  Id: number
  Ad: string
  Aciklama: string
  ParaBirimi: string
  BaslangicTarihi?: string | null
  BitisTarihi?: string | null
  AktifMi: boolean
  VarsayilanMi: boolean
  FiyatlandirmaYontemi: string
  FiyatlandirmaDegeri?: number | null
  OlusturmaTarihi: string
}

export type FiyatListesiOlustur = {
  Ad: string
  Aciklama?: string | null
  ParaBirimi?: string | null
  BaslangicTarihi?: string | null
  BitisTarihi?: string | null
  VarsayilanMi: boolean
  FiyatlandirmaYontemi: string
  FiyatlandirmaDegeri?: number | null
}

export type FiyatListesiGuncelle = FiyatListesiOlustur & { AktifMi: boolean }

export type FiyatListesiUrun = {
  Id: number
  FiyatListesiId: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  SabitSatisFiyati?: number | null
  KarOrani?: number | null
  KarTutari?: number | null
  IscilikTutari?: number | null
  BaslangicTarihi?: string | null
  BitisTarihi?: string | null
  AktifMi: boolean
}

export type FiyatListesiUrunOlustur = {
  UrunId: number
  SabitSatisFiyati?: number | null
  KarOrani?: number | null
  KarTutari?: number | null
  IscilikTutari?: number | null
  BaslangicTarihi?: string | null
  BitisTarihi?: string | null
}

export type FiyatListesiUrunGuncelle = Omit<FiyatListesiUrunOlustur, 'UrunId'> & { AktifMi: boolean }

export type FiyatListesiOnizlemeSatir = {
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  Fiyat: number
  UrunOzelMi: boolean
}

export type FiyatSonuc = {
  UrunId: number
  Fiyat: number
  IndirimOncesiFiyat: number
  Kaynak: string
  KaynakEtiketi: string
  FiyatListesiId?: number | null
  FiyatListesiAdi?: string | null
  UygulananIndirimOrani?: number | null
}

export type FiyatBelirleIstek = {
  UrunId: number
  CariId?: number | null
  SubeId?: number | null
  ManuelFiyat?: number | null
}
