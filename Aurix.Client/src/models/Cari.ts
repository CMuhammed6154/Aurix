/** Cari UI modelleri (PascalCase — ekran tarafı). */

export type CariListe = {
  Id: number
  CariNo: string
  CariTipi: string
  MusteriMi: boolean
  TedarikciMi: boolean
  TicariRolEtiket: string
  GorunenAd: string
  AdSoyad: string
  FirmaAdi: string
  Unvan: string
  KisaAdi: string
  Telefon: string
  Email: string
  VergiNumarasi: string
  CariGrubuId?: number | null
  CariGrubuAdi?: string
  CariGrubu: string
  AktifMi: boolean
  /** Güncel net bakiye (Borç − Alacak), tüm şubeler / tüm zamanlar. */
  Bakiye: number
}

export type Cari = {
  Id: number
  FirmaId: number
  CariNo: string
  CariTipi: string
  MusteriMi: boolean
  TedarikciMi: boolean
  TicariRolEtiket: string
  AdSoyad: string
  FirmaAdi: string
  Unvan: string
  KisaAdi: string
  GorunenAd: string
  VergiDairesi: string
  VergiNumarasi: string
  TcKimlikNo: string
  Telefon: string
  Telefon2: string
  Email: string
  WebSitesi: string
  CariGrubuId?: number | null
  CariGrubuAdi?: string
  CariGrubu: string
  OzelKod1: string
  OzelKod2: string
  RiskLimiti?: number | null
  VadeGun?: number | null
  /** Müşteriye atanmış fiyat listesi (C7) — boş/null ise standart fiyatlandırma kullanılır. */
  FiyatListesiId?: number | null
  FiyatListesiAdi?: string | null
  /** Müşteriye özel indirim oranı (%, 0-100) — C7. */
  OzelIndirimOrani?: number | null
  Aciklama: string
  AktifMi: boolean
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncelleyenKullaniciId?: number | null
  GuncellemeTarihi?: string | null
  /** Güncel net bakiye (Borç − Alacak), tüm şubeler / tüm zamanlar. */
  Bakiye: number
}

export type CariAdres = {
  Id: number
  CariId: number
  AdresTipi: string
  Adres: string
  Il: string
  Ilce: string
  VarsayilanMi: boolean
}

export type CariYetkili = {
  Id: number
  CariId: number
  AdSoyad: string
  Telefon: string
  Email: string
  Aciklama: string
}

export type CariDetay = {
  Cari: Cari
  Adresler: CariAdres[]
  Yetkililer: CariYetkili[]
}

export type CariHareket = {
  Id: number
  FirmaId: number
  SubeId: number
  CariId: number
  HareketTarihi: string
  HareketTipi: string
  Aciklama: string
  Borc: number
  Alacak: number
  KaynakTipi: string
  KaynakId?: number | null
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
}

export type CariBakiye = {
  ToplamBorc: number
  ToplamAlacak: number
  NetBakiye: number
}

/** Manuel hareket ekleme — açılış bakiyesi, ödeme, tahsilat vb. */
export type CariHareketOlustur = {
  HareketTarihi: string
  HareketTipi: string
  Borc: number
  Alacak: number
  Aciklama?: string
}

/** Oluşturma / güncelleme — CariNo istemciden gönderilmez. */
export type CariOlustur = {
  CariTipi: string
  MusteriMi: boolean
  TedarikciMi: boolean
  AdSoyad?: string
  FirmaAdi?: string
  Unvan?: string
  KisaAdi?: string
  VergiDairesi?: string
  VergiNumarasi?: string
  TcKimlikNo?: string
  Telefon?: string
  Telefon2?: string
  Email?: string
  WebSitesi?: string
  CariGrubuId?: number | null
  OzelKod1?: string
  OzelKod2?: string
  RiskLimiti?: number | null
  VadeGun?: number | null
  FiyatListesiId?: number | null
  OzelIndirimOrani?: number | null
  Aciklama?: string
}

export type CariGuncelle = CariOlustur

export type CariGrubu = {
  Id: number
  FirmaId: number
  Kod: string
  Ad: string
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type CariAdresOlustur = {
  AdresTipi: string
  Adres?: string
  Il?: string
  Ilce?: string
  VarsayilanMi?: boolean
}

export type CariYetkiliOlustur = {
  AdSoyad: string
  Telefon?: string
  Email?: string
  Aciklama?: string
}

export const CARI_TIPLERI = [
  { deger: 'Kisi', etiket: 'Şahıs' },
  { deger: 'Firma', etiket: 'Firma' },
] as const

export const CARI_ADRES_TIPLERI = [
  { deger: 'Fatura', etiket: 'Fatura' },
  { deger: 'Sevk', etiket: 'Sevk' },
  { deger: 'Diger', etiket: 'Diğer' },
] as const

export const CARI_HAREKET_TIPLERI = [
  { deger: 'Borc', etiket: 'Borç' },
  { deger: 'Alacak', etiket: 'Alacak' },
  { deger: 'Acilis', etiket: 'Açılış' },
  { deger: 'Odeme', etiket: 'Ödeme' },
  { deger: 'Tahsilat', etiket: 'Tahsilat' },
] as const

export type CariFormSekme = 'genel' | 'vergi' | 'iletisim'

export const CARI_FORM_SEKMELER: { id: CariFormSekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgiler' },
  { id: 'vergi', etiket: 'Vergi / Kimlik' },
  { id: 'iletisim', etiket: 'İletişim' },
]

export function cariTipEtiket(tip: string): string {
  return CARI_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip
}

export function cariTicariRolEtiket(musteriMi: boolean, tedarikciMi: boolean): string {
  if (musteriMi && tedarikciMi) return 'Müşteri / Tedarikçi'
  if (musteriMi) return 'Müşteri'
  if (tedarikciMi) return 'Tedarikçi'
  return 'Diğer'
}
