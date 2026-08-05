export type FirmaAyar = {
  Id: number
  FirmaAdi: string
  KisaAd: string
  LogoUrl: string
  VergiDairesi: string
  VergiNo: string
  Telefon: string
  Email: string
  WebSitesi: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VarsayilanSubeId: number | null
  ParaBirimi: string
  TarihFormati: string
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type FirmaAyarGuncelleIstek = {
  FirmaAdi: string
  KisaAd: string
  LogoUrl: string
  VergiDairesi: string
  VergiNo: string
  Telefon: string
  Email: string
  WebSitesi: string
  Adres: string
  Il: string
  Ilce: string
  PostaKodu: string
  VarsayilanSubeId: number | null
  ParaBirimi: string
  TarihFormati: string
}

export const PARA_BIRIMLERI = ['TRY', 'USD', 'EUR', 'GBP'] as const

export const TARIH_FORMATLARI = ['dd.MM.yyyy', 'yyyy-MM-dd', 'dd/MM/yyyy', 'MM/dd/yyyy'] as const
