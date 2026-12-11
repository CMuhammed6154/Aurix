export type FirmaKullanici = {
  Id: number
  AdSoyad: string
  Email: string
  AktifMi: boolean
  OlusturmaTarihi: string
  Roller: string[]
  RolIdleri: number[]
  Subeler: { SubeId: number; SubeAdi: string }[]
}

export type FirmaKullaniciOlustur = {
  AdSoyad: string
  Email: string
  Sifre: string
  RolIdleri: number[]
  SubeIdleri: number[]
  AktifMi: boolean
}

export type FirmaKullaniciGuncelle = {
  AdSoyad: string
  Email: string
  RolIdleri: number[]
  SubeIdleri: number[]
  AktifMi: boolean
}

export type FirmaRol = {
  Id: number
  RolAdi: string
  Aciklama: string
  AktifMi: boolean
  OlusturmaTarihi: string
  KullaniciSayisi: number
}

export type FirmaSayfa = {
  Id: number
  SayfaKodu: string
  SayfaAdi: string
  SiraNo: number
  AktifMi: boolean
}

export type FirmaRolSayfaYetki = {
  SayfaId: number
  SayfaKodu: string
  SayfaAdi: string
  SiraNo: number
  /** Alt sayfa ise bağlı olduğu ana sayfa kodu; ana sayfada null. */
  UstSayfaKodu: string | null
  GorebilirMi: boolean
  DegistirebilirMi: boolean
  EkleyebilirMi: boolean
  GuncelleyebilirMi: boolean
  SilebilirMi: boolean
}

export type FirmaOturumSube = {
  SubeId: number
  SubeAdi: string
  SubeKodu?: string
  YetkiliKisi?: string
  Telefon?: string
  Email?: string
  Adres?: string
  Il?: string
  Ilce?: string
  PostaKodu?: string
  VergiDairesi?: string
  VergiNo?: string
  AktifMi: boolean
}

export type FirmaSubeGuncelleIstek = {
  YetkiliKisi?: string
  Telefon?: string
  Email?: string
  Adres?: string
  Il?: string
  Ilce?: string
  PostaKodu?: string
  VergiDairesi?: string
  VergiNo?: string
}
