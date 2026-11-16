export type FirmaSubeOzet = {
  SubeId: number
  SubeGuid: string
  SubeAdi: string
}

export type FirmaOturum = {
  Token: string
  AccessToken: string
  RefreshToken: string
  SonKullanma: string
  KullaniciId: number
  FirmaId: number
  FirmaAdi: string
  AltAlanAdi: string
  KullaniciAdi: string
  AdSoyad: string
  Email: string
  Roller: string[]
  Yetkiler: string[]
  /** Firmanın geçerli lisans paketindeki modül listesi. Boş = kısıt yok. */
  LisansModulleri: string[]
  Subeler: FirmaSubeOzet[]
  AktifSubeId: number | null
  GirisTarihi: string
}
