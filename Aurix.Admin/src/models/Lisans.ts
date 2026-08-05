export type Lisans = {
  Id: number
  FirmaId: number
  FirmaAdi: string
  LisansPaketiId: string
  PaketAdi: string
  BaslangicTarihi: string
  BitisTarihi: string
  MaksimumKullaniciSayisi: number
  MaxSubeSayisi: number
  ModulListesi: string[]
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type LisansOlusturIstek = {
  FirmaId: number
  LisansPaketiId: string
  BaslangicTarihi: string
  BitisTarihi: string
}

export type LisansGuncelleIstek = {
  FirmaId: number
  LisansPaketiId: string
  BaslangicTarihi: string
  BitisTarihi: string
  AktifMi: boolean
}
