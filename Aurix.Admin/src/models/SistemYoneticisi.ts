export type SistemYoneticisi = {
  Id: number
  AdSoyad: string
  Email: string
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type SistemYoneticisiOlusturIstek = {
  AdSoyad: string
  Email: string
  Sifre: string
  AktifMi: boolean
}

export type SistemYoneticisiGuncelleIstek = {
  AdSoyad: string
  Email: string
  Sifre?: string
  AktifMi: boolean
}
