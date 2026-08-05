export type FirmaLisansOzet = {
  Id: number
  PaketAdi: string
  BaslangicTarihi: string
  BitisTarihi: string
  MaxSubeSayisi: number
  AktifMi: boolean
}

export type FirmaSubeOzet = {
  Id: number
  Guid: string
  FirmaId: number
  SubeAdi: string
  SubeKodu: string
  YetkiliKisi: string
  Telefon: string
  Email: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VergiDairesi: string
  VergiNo: string
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type FirmaDetay = {
  Id: number
  Guid: string
  FirmaAdi: string
  AltAlanAdi: string
  VeritabaniAdi: string
  BaglantiBilgisiVarMi: boolean
  AktifMi: boolean
  OlusturmaTarihi: string
  Lisanslar: FirmaLisansOzet[]
  Subeler: FirmaSubeOzet[]
}
