/** Şube bazlı stok bakiyesi ve stok hareket UI modelleri. */

export type StokListe = {
  Id: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  SubeId: number
  SubeAdi?: string | null
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
}

export type Stok = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  UrunAktifMi: boolean
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
}

export type StokHareketListe = {
  Id: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  SubeId: number
  SubeAdi?: string | null
  HareketTipi: string
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  AyarId?: number | null
  AyarAdi?: string | null
  OncekiStok?: number | null
  SonrakiStok?: number | null
  IlgiliHareketId?: number | null
  HareketTarihi: string
  KaynakTipi: string
  KaynakId?: number | null
  Aciklama: string
  OlusturanKullaniciId: number
}

export type StokHareket = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  HareketTipi: string
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  AyarId?: number | null
  AyarAdi?: string | null
  OncekiStok?: number | null
  SonrakiStok?: number | null
  IlgiliHareketId?: number | null
  HareketTarihi: string
  Aciklama: string
  KaynakTipi: string
  KaynakId?: number | null
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
}

export type StokHareketManuel = {
  UrunId: number
  SubeId: number
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  HareketTarihi: string
  Aciklama?: string | null
}

export type StokTransfer = {
  UrunId: number
  KaynakSubeId: number
  HedefSubeId: number
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  HareketTarihi: string
  Aciklama?: string | null
}

export type StokHareketModu = 'giris' | 'cikis' | 'transfer'

export const STOK_HAREKET_TIPLERI = [
  { deger: 'ManuelGiris', etiket: 'Manuel giriş' },
  { deger: 'ManuelCikis', etiket: 'Manuel çıkış' },
  { deger: 'AlisGirisi', etiket: 'Alış girişi' },
  { deger: 'SatisCikisi', etiket: 'Satış çıkışı' },
  { deger: 'TransferGirisi', etiket: 'Transfer girişi' },
  { deger: 'TransferCikisi', etiket: 'Transfer çıkışı' },
  { deger: 'IadeGirisi', etiket: 'İade girişi' },
  { deger: 'IadeCikisi', etiket: 'İade çıkışı' },
  { deger: 'TamirGirisi', etiket: 'Tamir girişi' },
  { deger: 'TamirCikisi', etiket: 'Tamir çıkışı' },
  { deger: 'Giris', etiket: 'Giriş (eski)' },
  { deger: 'Cikis', etiket: 'Çıkış (eski)' },
] as const

export function stokHareketTipiEtiket(tip: string): string {
  const bulunan = STOK_HAREKET_TIPLERI.find((t) => t.deger === tip)
  if (bulunan) return bulunan.etiket
  switch (tip) {
    case 'Devir':
      return 'Devir'
    case 'TransferGiris':
      return 'Transfer giriş (eski)'
    case 'TransferCikis':
      return 'Transfer çıkış (eski)'
    default:
      return tip || '—'
  }
}
