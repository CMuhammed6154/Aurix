export type BildirimTuru = 'Bilgi' | 'Basari' | 'Uyari' | 'Hata' | 'Sistem'

export type Bildirim = {
  Id: string
  FirmaId: number | null
  KullaniciId: number | null
  Baslik: string
  Mesaj: string
  BildirimTuru: BildirimTuru | string
  OkunduMu: boolean
  OlusturmaTarihi: string
  OkunmaTarihi: string | null
  AktifMi: boolean
  AdminKaynakliMi?: boolean
}

export type BildirimListe = {
  Ogeler: Bildirim[]
  OkunmamisSayisi: number
}

export type BildirimOlusturIstek = {
  FirmaId?: number | null
  KullaniciId?: number | null
  Baslik: string
  Mesaj: string
  BildirimTuru: BildirimTuru | string
  TumFirmalaraMi?: boolean
}

export type BildirimOlusturSonuc = {
  Bildirim: Bildirim
  Adet: number
}
