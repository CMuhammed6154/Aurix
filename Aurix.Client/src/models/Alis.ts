/** Alış belgesi UI modelleri — durum: Taslak / Tamamlandi / Iptal. */

export const ALIS_DURUMLARI = [
  { deger: 'Taslak', etiket: 'Taslak' },
  { deger: 'Tamamlandi', etiket: 'Tamamlandı' },
  { deger: 'Iptal', etiket: 'İptal' },
] as const

export type AlisDurum = (typeof ALIS_DURUMLARI)[number]['deger']

export const PARA_BIRIMLERI = ['TRY', 'USD', 'EUR'] as const

export type AlisListe = {
  Id: number
  AlisNo: string
  AlisTarihi: string
  SubeId: number
  SubeAdi?: string | null
  CariId?: number | null
  CariAdi?: string | null
  GenelToplam: number
  ParaBirimi: string
  Durum: string
  OlusturanKullaniciId: number
  AlisTuru?: string
  HurdaSahibiAdi?: string
}

export type AlisKalem = {
  Id: number
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  BirimFiyat: number
  IndirimTutari: number
  KdvOrani?: number | null
  IscilikTutari: number
  TasMaliyeti: number
  DigerMaliyet: number
  SatirToplami: number
  SiraNo: number

  // ---- C6: belgeye özel hesaplama anlık görüntüsü (yalnızca görüntüleme; sunucu hesaplar) ----
  AyarId?: number | null
  AyarAdi?: string | null
  Milyem?: number | null
  BrutGram?: number | null
  TasGram?: number | null
  FireMiktari?: number | null
  AltinKuru?: number | null
  DovizKuru?: number | null
}

export type AlisOdeme = {
  Id: number
  OdemeTipi: string
  KasaId: number
  KasaAdi?: string | null
  Tutar: number
  ParaBirimi: string
  /** Ödemenin yansıdığı kasanın para birimi. */
  KasaParaBirimi: string
  /** Kasadan çıkan tutar (KasaParaBirimi cinsinden). Dönüşüm yoksa Tutar ile aynıdır. */
  KasaTutari: number
  /** Dönüşümde kullanılan kur; para birimleri aynıysa null. */
  KurDegeri?: number | null
  Aciklama: string
}

export type Alis = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  AlisNo: string
  CariId?: number | null
  CariAdi?: string | null
  AlisTarihi: string
  AraToplam: number
  IndirimTutari: number
  GenelToplam: number
  ParaBirimi: string
  Aciklama: string
  Durum: string
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
  AlisTuru?: string
  HurdaSahibiAdi?: string
  HurdaSahibiKimlikNo?: string
  HurdaSahibiTelefon?: string
  Kalemler: AlisKalem[]
  Odemeler: AlisOdeme[]
}

export type AlisKalemOlustur = {
  UrunId: number
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  BirimFiyat: number
  IndirimTutari: number
  KdvOrani?: number | null
  /** Verilmezse ürün kartındaki işçilik tutarı kullanılır. */
  IscilikTutari?: number | null
  /** Taş maliyeti (birim, C-18) — verilmezse 0. */
  TasMaliyeti?: number | null
  /** Diğer ek maliyet (birim, C-18) — verilmezse 0. */
  DigerMaliyet?: number | null
}

export type AlisOdemeOlustur = {
  OdemeTipi: string
  KasaId: number
  Tutar: number
  Aciklama?: string | null
}

export type AlisOlustur = {
  SubeId: number
  CariId?: number | null
  AlisTarihi: string
  ParaBirimi: string
  IndirimTutari: number
  Aciklama?: string | null
  Tamamla: boolean
  /** Normal (varsayılan) | Hurda. */
  AlisTuru?: string
  HurdaSahibiAdi?: string | null
  HurdaSahibiKimlikNo?: string | null
  HurdaSahibiTelefon?: string | null
  Kalemler: AlisKalemOlustur[]
  Odemeler: AlisOdemeOlustur[]
}

export type AlisGuncelle = {
  CariId?: number | null
  HurdaSahibiAdi?: string | null
  HurdaSahibiKimlikNo?: string | null
  HurdaSahibiTelefon?: string | null
  AlisTarihi: string
  IndirimTutari: number
  Aciklama?: string | null
  Kalemler: AlisKalemOlustur[]
  Odemeler: AlisOdemeOlustur[]
}

export function alisDurumEtiket(durum: string): string {
  return ALIS_DURUMLARI.find((d) => d.deger === durum)?.etiket ?? durum
}

export function alisTaslakMi(durum: string): boolean {
  return durum === 'Taslak'
}

export function alisTamamlandiMi(durum: string): boolean {
  return durum === 'Tamamlandi'
}

/** Satır tutarı (görüntüleme) — miktar × (birim fiyat + işçilik) − satır indirimi. */
export function alisKalemSatirToplami(
  miktar: number,
  birimFiyat: number,
  indirimTutari: number,
  iscilikTutari = 0,
  tasMaliyeti = 0,
  digerMaliyet = 0,
): number {
  return Math.max(0, miktar * (birimFiyat + iscilikTutari + tasMaliyeti + digerMaliyet) - indirimTutari)
}
