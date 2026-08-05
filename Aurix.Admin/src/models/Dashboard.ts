export type DashboardYaklasanLisans = {
  FirmaId: number
  FirmaAdi: string
  PaketAdi: string
  BitisTarihi: string
  AktifMi: boolean
}

export type DashboardSonFirma = {
  FirmaAdi: string
  AltAlanAdi: string
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type DashboardSistemIslem = {
  Id: string
  Islem: string
  Aciklama: string
  OlusturmaTarihi: string
  KullaniciAdi: string
}

export type Dashboard = {
  ToplamFirma: number
  AktifFirma: number
  PasifFirma: number
  ToplamSistemYoneticisi: number
  AktifLisans: number
  YaklasanLisanslar: DashboardYaklasanLisans[]
  SonFirmalar: DashboardSonFirma[]
  SonSistemIslemleri: DashboardSistemIslem[]
}
