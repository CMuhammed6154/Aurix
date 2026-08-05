export type HataLogDurum = 'Yeni' | 'Incelendi' | 'Cozuldu' | 'GormezdenGelindi'

export type HataLog = {
  Id: string
  FirmaId: number | null
  FirmaAdi: string | null
  KullaniciId: number | null
  HataKodu: string
  HataMesaji: string
  StackTrace: string | null
  RequestUrl: string
  HttpMethod: string
  IpAdresi: string
  OlusturmaTarihi: string
  Durum: HataLogDurum | string
}

export type HataLogFiltre = {
  BaslangicTarihi?: string
  BitisTarihi?: string
  FirmaId?: string | number
  HataKodu?: string
  Durum?: string
}
