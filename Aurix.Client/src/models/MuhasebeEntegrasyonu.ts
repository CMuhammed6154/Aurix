export const MUHASEBE_SAGLAYICILARI = [
  { deger: 'Yok', etiket: 'Kapalı' },
  { deger: 'Parasut', etiket: 'Paraşüt' },
  { deger: 'Logo', etiket: 'Logo (Tiger/Go)' },
  { deger: 'Mikro', etiket: 'Mikro (ETA/Run)' },
] as const

export type MuhasebeSaglayici = (typeof MUHASEBE_SAGLAYICILARI)[number]['deger']

export function saglayiciDesteklimi(saglayici: string): boolean {
  return saglayici === 'Parasut'
}

export type MuhasebeEntegrasyonAyar = {
  Id: number
  Saglayici: string
  AktifMi: boolean
  OtomatikGonderimMi: boolean
  ApiUrl: string
  KullaniciAdi: string
  FirmaKodu: string
  EkBilgi: string
  ApiAnahtariTanimliMi: boolean
  SifreTanimliMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi: string | null
}

export type MuhasebeEntegrasyonAyarGuncelleIstek = {
  Saglayici: string
  AktifMi: boolean
  OtomatikGonderimMi: boolean
  ApiUrl: string
  KullaniciAdi: string
  FirmaKodu: string
  EkBilgi: string
  /** undefined → değiştirme, '' → sil, dolu → güncelle */
  ApiAnahtari?: string
  Sifre?: string
}

export type MuhasebeGonderimKaydi = {
  Id: number
  HareketTipi: string
  HareketId: number
  HareketNo: string | null
  Durum: string
  DenemeSayisi: number
  HataMesaji: string
  DisKayitId: string | null
  OlusturmaTarihi: string
  SonDenemeTarihi: string | null
}

export function durumEtiketi(durum: string): string {
  switch (durum) {
    case 'Beklemede':
      return 'Beklemede'
    case 'Gonderildi':
      return 'Gönderildi'
    case 'Hata':
      return 'Hata'
    case 'Desteklenmiyor':
      return 'Desteklenmiyor'
    default:
      return durum
  }
}
