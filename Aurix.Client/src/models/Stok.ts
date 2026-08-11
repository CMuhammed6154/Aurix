/** Şube bazlı stok bakiyesi ve manuel hareket UI modelleri. */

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
  HareketTarihi: string
  KaynakTipi: string
  KaynakId?: number | null
  Aciklama: string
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

export type StokHareketModu = 'giris' | 'cikis'

export function stokHareketTipiEtiket(tip: string): string {
  switch (tip) {
    case 'Giris':
      return 'Giriş'
    case 'Cikis':
      return 'Çıkış'
    case 'Devir':
      return 'Devir'
    case 'TransferGiris':
      return 'Transfer giriş'
    case 'TransferCikis':
      return 'Transfer çıkış'
    default:
      return tip || '—'
  }
}
