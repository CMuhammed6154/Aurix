export type DosyaTuru = 'logo' | 'dokuman' | 'resim' | 'yedek'

export type DosyaBilgisi = {
  Id: string
  FirmaId: number
  DosyaAdi: string
  OrjinalDosyaAdi: string
  DosyaYolu: string
  DosyaUzantisi: string
  DosyaBoyutu: number
  DosyaTuru: DosyaTuru | string
  MimeType: string
  YukleyenKullaniciId: number | null
  OlusturmaTarihi: string
  AktifMi: boolean
  ErisimUrl: string
}
