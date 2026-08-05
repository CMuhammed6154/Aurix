export type SistemLog = {
  Id: string
  FirmaId: number | null
  FirmaAdi: string | null
  KullaniciId: number | null
  KullaniciAdi: string
  Islem: string
  Modul: string
  Aciklama: string
  IpAdresi: string
  TarayiciBilgisi: string
  BasariliMi: boolean
  OlusturmaTarihi: string
}

export type SistemLogFiltre = {
  BaslangicTarihi?: string
  BitisTarihi?: string
  FirmaId?: number | ''
  Modul?: string
  KullaniciAdi?: string
  BasariliMi?: '' | 'true' | 'false'
}
