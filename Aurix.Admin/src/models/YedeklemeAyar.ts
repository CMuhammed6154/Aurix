export type YedeklemeAyar = {
  Id: string
  FirmaId: number | null
  FirmaAdi: string | null
  AktifMi: boolean
  YedeklemePeriyodu: string
  CalismaSaati: string
  SonCalismaTarihi: string | null
  SonrakiCalismaTarihi: string | null
  SaklamaGunSayisi: number
}

export type YedeklemeAyarKaydet = {
  FirmaId: number | null
  AktifMi: boolean
  YedeklemePeriyodu: string
  CalismaSaati: string
  SaklamaGunSayisi: number
}
