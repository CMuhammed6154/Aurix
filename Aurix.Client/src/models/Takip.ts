export type CekSenet = {
  Id: number
  SubeId: number
  Tur: string
  Yon: string
  BelgeNo: string
  CariId?: number | null
  CariAdi?: string | null
  Tutar: number
  ParaBirimi: string
  DuzenlemeTarihi: string
  VadeTarihi: string
  BankaAdi: string
  Durum: string
  Aciklama: string
  KalanGun: number
}

export type CekSenetOlustur = {
  Tur: string
  Yon: string
  BelgeNo?: string
  CariId?: number | null
  Tutar: number
  ParaBirimi?: string
  VadeTarihi: string
  BankaAdi?: string
  Aciklama?: string
}

export type SiparisEmanet = {
  Id: number
  SubeId: number
  Tur: string
  CariId: number
  CariAdi?: string | null
  UrunAciklama: string
  Gram?: number | null
  ToplamTutar: number
  Kapora: number
  Kalan: number
  ParaBirimi: string
  TeslimTarihi?: string | null
  Durum: string
  Aciklama: string
  OlusturmaTarihi: string
}

export type SiparisEmanetOlustur = {
  Tur: string
  CariId: number
  UrunAciklama: string
  Gram?: number | null
  ToplamTutar: number
  Kapora: number
  ParaBirimi?: string
  TeslimTarihi?: string | null
  Aciklama?: string
  KasaId?: number | null
}

export type StokSayimListe = {
  Id: number
  SubeId: number
  SubeAdi?: string | null
  SayimTarihi: string
  Durum: string
  Aciklama: string
  KalemSayisi: number
  FarkliKalemSayisi: number
}

export type StokSayimKalem = {
  Id: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  SistemMiktari: number
  SayilanMiktar?: number | null
  Fark?: number | null
}

export type StokSayimDetay = {
  Sayim: StokSayimListe
  Kalemler: StokSayimKalem[]
}

export const CEK_DURUM_ETIKET: Record<string, string> = {
  Beklemede: 'Beklemede',
  Tamamlandi: 'Tamamlandı',
  Karsiliksiz: 'Karşılıksız',
  Iptal: 'İptal',
}

export const SIPARIS_DURUM_ETIKET: Record<string, string> = {
  Acik: 'Açık',
  Teslim: 'Teslim edildi',
  Iptal: 'İptal',
}

export const SAYIM_DURUM_ETIKET: Record<string, string> = {
  Acik: 'Açık',
  Tamamlandi: 'Tamamlandı',
  Iptal: 'İptal',
}
