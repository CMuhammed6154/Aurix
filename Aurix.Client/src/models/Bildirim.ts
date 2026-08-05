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
}

export type BildirimListe = {
  Ogeler: Bildirim[]
  OkunmamisSayisi: number
}

export type BildirimOlusturIstek = {
  Baslik: string
  Mesaj: string
  BildirimTuru: BildirimTuru | string
  KullaniciId?: number | null
}

export type BildirimOlusturSonuc = {
  Bildirim: Bildirim
  Adet: number
}
