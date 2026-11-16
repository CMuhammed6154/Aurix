/** Şube bazlı banka hesabı ve banka hareket UI modelleri. */

export type BankaHesapListe = {
  Id: number
  SubeId: number
  SubeAdi?: string | null
  BankaAdi: string
  HesapAdi: string
  Iban: string
  ParaBirimi: string
  Bakiye: number
  AktifMi: boolean
}

export type BankaHesap = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  BankaAdi: string
  BankaSubeAdi: string
  BankaSubeKodu: string
  HesapAdi: string
  Iban: string
  HesapNo: string
  ParaBirimi: string
  Aciklama: string
  Bakiye: number
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
}

export type BankaHareketListe = {
  Id: number
  BankaHesapId: number
  HesapAdi?: string | null
  SubeId: number
  SubeAdi?: string | null
  HareketTipi: string
  Tutar: number
  ParaBirimi: string
  OncekiBakiye: number
  SonrakiBakiye: number
  CariId?: number | null
  CariAdi?: string | null
  KaynakTipi: string
  KaynakId?: number | null
  IlgiliHareketId?: number | null
  HareketTarihi: string
  Aciklama: string
  OlusturanKullaniciId: number
}

export type BankaHareket = BankaHareketListe & {
  FirmaId: number
  OlusturmaTarihi: string
}

export type BankaHesapOlustur = {
  SubeId: number
  BankaAdi: string
  BankaSubeAdi?: string | null
  BankaSubeKodu?: string | null
  HesapAdi: string
  Iban: string
  HesapNo?: string | null
  ParaBirimi: string
  Aciklama?: string | null
}

export type BankaHesapGuncelle = {
  BankaAdi: string
  BankaSubeAdi?: string | null
  BankaSubeKodu?: string | null
  HesapAdi: string
  Iban: string
  HesapNo?: string | null
  Aciklama?: string | null
  AktifMi: boolean
}

export type BankaHareketOlustur = {
  BankaHesapId: number
  HareketTipi: string
  Tutar: number
  HareketTarihi: string
  CariId?: number | null
  Aciklama?: string | null
}

export type BankaTransfer = {
  KaynakHesapId: number
  HedefHesapId: number
  Tutar: number
  HareketTarihi: string
  Aciklama?: string | null
}

export type BankaDialogModu = 'form' | 'islem' | 'transfer' | null

export const BANKA_PARA_BIRIMLERI = ['TRY', 'USD', 'EUR'] as const

export const BANKA_HAREKET_TIPLERI = [
  { value: 'GelenHavale', label: 'Gelen Havale/EFT' },
  { value: 'GidenHavale', label: 'Giden Havale/EFT' },
  { value: 'Tahsilat', label: 'Tahsilat' },
  { value: 'Odeme', label: 'Ödeme' },
  { value: 'TransferCikisi', label: 'Transfer Çıkışı' },
  { value: 'TransferGirisi', label: 'Transfer Girişi' },
  { value: 'AcilisBakiyesi', label: 'Açılış Bakiyesi' },
  { value: 'Duzeltme', label: 'Düzeltme' },
] as const

export const BANKA_ISLEM_TIPLERI = [
  { value: 'GelenHavale', label: 'Gelen Havale/EFT' },
  { value: 'GidenHavale', label: 'Giden Havale/EFT' },
  { value: 'Tahsilat', label: 'Tahsilat' },
  { value: 'Odeme', label: 'Ödeme' },
  { value: 'AcilisBakiyesi', label: 'Açılış Bakiyesi' },
  { value: 'Duzeltme', label: 'Düzeltme' },
] as const

export function bankaHareketTipiEtiket(tip: string): string {
  return BANKA_HAREKET_TIPLERI.find((t) => t.value === tip)?.label ?? tip
}
