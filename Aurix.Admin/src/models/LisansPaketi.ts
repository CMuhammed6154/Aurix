export const LISANS_MODULLERI = [
  'Cari',
  'Ürün',
  'Stok',
  'Satış',
  'Kasa',
  'Raporlar',
  'Ayarlar',
  'Kullanıcı Yönetimi',
] as const

export type LisansPaketi = {
  Id: string
  PaketAdi: string
  Aciklama: string
  MaksimumKullaniciSayisi: number
  MaksimumSubeSayisi: number
  ModulListesi: string[]
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type LisansPaketiOlusturIstek = {
  PaketAdi: string
  Aciklama: string
  MaksimumKullaniciSayisi: number
  MaksimumSubeSayisi: number
  ModulListesi: string[]
  AktifMi: boolean
}

export type LisansPaketiGuncelleIstek = LisansPaketiOlusturIstek
