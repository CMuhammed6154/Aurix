export type Firma = {
  Id: number
  FirmaAdi: string
  AltAlanAdi: string
  VeritabaniAdi: string
  SifreliBaglantiBilgisi: string | null
  AktifMi: boolean
  OlusturmaTarihi: string
  LisansPaketAdi: string | null
  LisansBitisTarihi: string | null
  LisansAktifMi: boolean | null
}

export type FirmaOlusturIstek = {
  FirmaAdi: string
  AltAlanAdi: string
  LisansPaketiId: string
  IlkSubeAdi: string
  YoneticiAdSoyad: string
  YoneticiEmail: string
  YoneticiSifre: string
}

export type FirmaGuncelleIstek = {
  FirmaAdi: string
  AltAlanAdi: string
  VeritabaniAdi: string
  SifreliBaglantiBilgisi?: string | null
  AktifMi: boolean
}
