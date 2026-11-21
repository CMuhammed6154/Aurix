/** Satış belgesi UI modelleri — durum: Taslak / Tamamlandi / Iptal. */

export const SATIS_DURUMLARI = [
  { deger: 'Taslak', etiket: 'Taslak' },
  { deger: 'Tamamlandi', etiket: 'Tamamlandı' },
  { deger: 'Iptal', etiket: 'İptal' },
] as const

export type SatisDurum = (typeof SATIS_DURUMLARI)[number]['deger']

export const PARA_BIRIMLERI = ['TRY', 'USD', 'EUR'] as const

export type SatisListe = {
  Id: number
  SatisNo: string
  SatisTarihi: string
  SubeId: number
  SubeAdi?: string | null
  CariId?: number | null
  CariAdi?: string | null
  GenelToplam: number
  ParaBirimi: string
  Durum: string
  OlusturanKullaniciId: number
}

export type SatisKalem = {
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
  /** Satılan malın maliyeti (COGS, TRY, C-18) — tamamlanmamış satışlarda null. */
  Maliyet?: number | null
  BrutKar?: number | null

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

export type SatisOdeme = {
  Id: number
  OdemeTipi: string
  KasaId: number
  KasaAdi?: string | null
  Tutar: number
  ParaBirimi: string
  /** Tahsilatın yansıdığı kasanın para birimi. */
  KasaParaBirimi: string
  /** Kasaya yansıyan tutar (KasaParaBirimi cinsinden). Dönüşüm yoksa Tutar ile aynıdır. */
  KasaTutari: number
  /** Dönüşümde kullanılan kur; para birimleri aynıysa null. */
  KurDegeri?: number | null
  Aciklama: string
}

export type Satis = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  SatisNo: string
  CariId?: number | null
  CariAdi?: string | null
  SatisTarihi: string
  AraToplam: number
  IndirimTutari: number
  GenelToplam: number
  ParaBirimi: string
  Aciklama: string
  Durum: string
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
  Kalemler: SatisKalem[]
  Odemeler: SatisOdeme[]
}

export type SatisKalemOlustur = {
  UrunId: number
  Miktar: number
  Gram?: number | null
  HasGram?: number | null
  BirimFiyat: number
  IndirimTutari: number
  KdvOrani?: number | null
  /** Verilmezse ürün kartındaki işçilik tutarı kullanılır. */
  IscilikTutari?: number | null
  /** Taş maliyeti (birim, C6) — verilmezse 0. */
  TasMaliyeti?: number | null
  /** Diğer ek maliyet (birim, C6) — verilmezse 0. */
  DigerMaliyet?: number | null
}

export type SatisOdemeOlustur = {
  OdemeTipi: string
  KasaId: number
  Tutar: number
  Aciklama?: string | null
}

export type SatisOlustur = {
  SubeId: number
  CariId?: number | null
  SatisTarihi: string
  ParaBirimi: string
  IndirimTutari: number
  Aciklama?: string | null
  Tamamla: boolean
  Kalemler: SatisKalemOlustur[]
  Odemeler: SatisOdemeOlustur[]
}

export type SatisGuncelle = {
  CariId?: number | null
  SatisTarihi: string
  IndirimTutari: number
  Aciklama?: string | null
  Kalemler: SatisKalemOlustur[]
  Odemeler: SatisOdemeOlustur[]
}

export function satisDurumEtiket(durum: string): string {
  return SATIS_DURUMLARI.find((d) => d.deger === durum)?.etiket ?? durum
}

export function satisTaslakMi(durum: string): boolean {
  return durum === 'Taslak'
}

export function satisTamamlandiMi(durum: string): boolean {
  return durum === 'Tamamlandi'
}

/** Satır tutarı (görüntüleme) — miktar × (birim fiyat + işçilik + taş + diğer) − satır indirimi. */
export function satisKalemSatirToplami(
  miktar: number,
  birimFiyat: number,
  indirimTutari: number,
  iscilikTutari = 0,
  tasMaliyeti = 0,
  digerMaliyet = 0,
): number {
  return Math.max(0, miktar * (birimFiyat + iscilikTutari + tasMaliyeti + digerMaliyet) - indirimTutari)
}
