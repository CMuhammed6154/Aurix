/** Şube bazlı kasa kartı ve kasa hareket UI modelleri. */

export type KasaListe = {
  Id: number
  SubeId: number
  SubeAdi?: string | null
  KasaAdi: string
  KasaKodu: string
  ParaBirimi: string
  Bakiye: number
  AktifMi: boolean
}

export type Kasa = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  KasaAdi: string
  KasaKodu: string
  ParaBirimi: string
  Aciklama: string
  Bakiye: number
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
}

export type KasaHareketListe = {
  Id: number
  KasaId: number
  KasaAdi?: string | null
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

export type KasaHareket = KasaHareketListe & {
  FirmaId: number
  OlusturmaTarihi: string
}

export type KasaOlustur = {
  SubeId: number
  KasaAdi: string
  KasaKodu: string
  ParaBirimi: string
  Aciklama?: string | null
}

export type KasaGuncelle = {
  KasaAdi: string
  KasaKodu: string
  Aciklama?: string | null
  AktifMi: boolean
}

export type KasaHareketOlustur = {
  KasaId: number
  HareketTipi: string
  Tutar: number
  HareketTarihi: string
  CariId?: number | null
  Aciklama?: string | null
}

export type KasaTransfer = {
  KaynakKasaId: number
  HedefKasaId: number
  Tutar: number
  HareketTarihi: string
  Aciklama?: string | null
}

export type KasaDialogModu = 'form' | 'islem' | 'transfer' | null

export const KASA_PARA_BIRIMLERI = ['TRY', 'USD', 'EUR'] as const

export const KASA_HAREKET_TIPLERI = [
  { value: 'Tahsilat', label: 'Tahsilat' },
  { value: 'Odeme', label: 'Ödeme' },
  { value: 'KasaGirisi', label: 'Kasa Girişi' },
  { value: 'KasaCikisi', label: 'Kasa Çıkışı' },
  { value: 'TransferCikisi', label: 'Transfer Çıkışı' },
  { value: 'TransferGirisi', label: 'Transfer Girişi' },
  { value: 'IadeTahsilat', label: 'İade Tahsilat' },
  { value: 'IadeOdeme', label: 'İade Ödeme' },
  { value: 'AcilisBakiyesi', label: 'Açılış Bakiyesi' },
  { value: 'Duzeltme', label: 'Düzeltme' },
] as const

export const KASA_ISLEM_TIPLERI = [
  { value: 'KasaGirisi', label: 'Kasa Girişi' },
  { value: 'KasaCikisi', label: 'Kasa Çıkışı' },
  { value: 'Tahsilat', label: 'Tahsilat' },
  { value: 'Odeme', label: 'Ödeme' },
  { value: 'AcilisBakiyesi', label: 'Açılış Bakiyesi' },
  { value: 'Duzeltme', label: 'Düzeltme' },
] as const

export function kasaHareketTipiEtiket(tip: string): string {
  return KASA_HAREKET_TIPLERI.find((t) => t.value === tip)?.label ?? tip
}
