export type Guncelleme = {
  Id: number
  Versiyon: string
  YayinTarihi: string
  Aciklama: string
  AktifMi: boolean
}

export type GuncellemeOlusturIstek = {
  Versiyon: string
  YayinTarihi: string
  Aciklama: string
  AktifMi: boolean
}

export type GuncellemeGuncelleIstek = GuncellemeOlusturIstek
