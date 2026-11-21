/** Ürün UI modelleri (PascalCase — ekran tarafı). */

export type UrunListe = {
  Id: number
  UrunNo: string
  UrunAdi: string
  UrunTipi: string
  UrunGrubuId?: number | null
  UrunGrubuAdi?: string | null
  KategoriId?: number | null
  KategoriAdi?: string | null
  MadenId?: number | null
  MadenAdi?: string | null
  AyarId?: number | null
  AyarAdi?: string | null
  Gram?: number | null
  IscilikTutari?: number | null
  AnaBarkod?: string | null
  AnaUrunId?: number | null
  VaryantEtiketi?: string | null
  AktifMi: boolean
}

export type Urun = {
  Id: number
  FirmaId: number
  UrunNo: string
  UrunAdi: string
  UrunTipi: string
  UrunGrubuId?: number | null
  UrunGrubuAdi?: string | null
  KategoriId?: number | null
  KategoriAdi?: string | null
  MarkaId?: number | null
  MarkaAdi?: string | null
  BirimId?: number | null
  BirimAdi?: string | null
  MadenId?: number | null
  MadenAdi?: string | null
  AyarId?: number | null
  AyarAdi?: string | null
  Model: string
  Koleksiyon: string
  Uretici: string
  GorselDosyaId?: string | null
  GorselAdi?: string | null
  GorselUrl?: string | null
  AnaUrunId?: number | null
  AnaUrunNo?: string | null
  AnaUrunAdi?: string | null
  VaryantEtiketi: string
  Gram?: number | null
  HasGram?: number | null
  BrutGram?: number | null
  TasGram?: number | null
  DigerBilesenGram?: number | null
  IscilikTuru: string
  IscilikTutari?: number | null
  FireHesapTipi: string
  FireDegeri?: number | null
  FireAsamasi: string
  TasMaliyeti: number
  DigerMaliyet: number
  SatisFiyatiTipi: string
  SatisFiyatiDegeri?: number | null
  GuncelSatisFiyati?: number | null
  GuncelMaliyet?: number | null
  FiyatGuncellemeTarihi?: string | null
  Aciklama: string
  AktifMi: boolean
  OlusturanKullaniciId: number
  OlusturmaTarihi: string
  GuncelleyenKullaniciId?: number | null
  GuncellemeTarihi?: string | null
}

export type UrunBarkod = {
  Id: number
  UrunId: number
  Barkod: string
  BarkodTipi: string
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type UrunTas = {
  Id: number
  UrunId: number
  TasId: number
  TasAdi?: string | null
  Adet: number
  Karat?: number | null
  Renk: string
  Berraklik: string
  Kesim: string
  Aciklama: string
}

export type UrunBilesen = {
  Id: number
  UrunId: number
  BilesenTuru: string
  Aciklama: string
  Agirlik?: number | null
  Adet: number
  BirimId?: number | null
  BirimAdi?: string | null
  BirimMaliyet?: number | null
  ToplamMaliyet?: number | null
  AktifMi: boolean
}

export type UrunBilesenOlustur = {
  BilesenTuru: string
  Aciklama?: string
  Agirlik?: number | null
  Adet: number
  BirimId?: number | null
  BirimMaliyet?: number | null
}

export const URUN_BILESEN_TURLERI = [
  { deger: 'AltinDisiMetal', etiket: 'Altın Dışı Metal' },
  { deger: 'DigerMalzeme', etiket: 'Diğer Malzeme' },
] as const

export type UrunSertifika = {
  Id: number
  UrunId: number
  SertifikaNo: string
  SertifikaTuru: string
  SertifikaKurumu: string
  SertifikaTarihi?: string | null
  Aciklama: string
  DosyaId?: string | null
  BelgeAdi: string
  BelgeUrl?: string | null
  AktifMi: boolean
  OlusturmaTarihi: string
}

export type UrunDetay = {
  Urun: Urun
  Barkodlar: UrunBarkod[]
  Taslar: UrunTas[]
  Bilesenler: UrunBilesen[]
  Sertifikalar: UrunSertifika[]
  Varyantlar: UrunListe[]
}

export type UrunBarkodOlustur = {
  Barkod: string
  BarkodTipi?: string
  AktifMi?: boolean
}

export type UrunTasOlustur = {
  TasId: number
  Adet: number
  Karat?: number | null
  Renk?: string
  Berraklik?: string
  Kesim?: string
  Aciklama?: string
}

export type UrunSertifikaOlustur = {
  SertifikaNo: string
  SertifikaTuru?: string
  SertifikaKurumu?: string
  SertifikaTarihi?: string | null
  Aciklama?: string
  DosyaId?: string | null
  BelgeAdi?: string
  AktifMi?: boolean
}

export type UrunSertifikaGuncelle = {
  SertifikaNo: string
  SertifikaTuru?: string
  SertifikaKurumu?: string
  SertifikaTarihi?: string | null
  Aciklama?: string
  DosyaId?: string | null
  BelgeAdi?: string
  DosyaGuncelle?: boolean
}

export type UrunOlustur = {
  UrunAdi: string
  UrunTipi: string
  UrunGrubuId?: number | null
  KategoriId?: number | null
  MarkaId?: number | null
  BirimId?: number | null
  MadenId?: number | null
  AyarId?: number | null
  Gram?: number | null
  IscilikTuru?: string
  IscilikTutari?: number | null
  BrutGram?: number | null
  DigerBilesenGram?: number
  FireHesapTipi?: string
  FireDegeri?: number | null
  FireAsamasi?: string
  TasMaliyeti?: number
  DigerMaliyet?: number
  SatisFiyatiTipi?: string
  SatisFiyatiDegeri?: number | null
  Aciklama?: string
  Model?: string
  Koleksiyon?: string
  Uretici?: string
  GorselDosyaId?: string | null
  GorselAdi?: string | null
  AnaUrunId?: number | null
  VaryantEtiketi?: string
  Barkodlar?: UrunBarkodOlustur[]
  Taslar?: UrunTasOlustur[]
  Bilesenler?: UrunBilesenOlustur[]
  Sertifikalar?: UrunSertifikaOlustur[]
}

export type UrunGuncelle = UrunOlustur

export type UrunFiyatGuncelle = {
  SatisFiyatiTipi: string
  SatisFiyatiDegeri?: number | null
}

export type UrunMaliyetFiyat = {
  UrunId: number
  BrutGram?: number | null
  TasGram?: number | null
  DigerBilesenGram?: number | null
  Gram?: number | null
  Milyem?: number | null
  HasGram?: number | null
  HasKuruAlis?: number | null
  HasKuruSatis?: number | null
  AltinMaliyeti: number
  IscilikMaliyeti: number
  TasMaliyeti: number
  DigerMaliyet: number
  FireMiktariGram: number
  FireMaliyeti: number
  ToplamMaliyet: number
  SatisFiyatiTipi: string
  SatisFiyati: number
  BrutKar: number
  KarMarjiYuzde: number
  KarOraniYuzde: number
}

export type UrunFiyatGecmisi = {
  Id: number
  UrunId: number
  SatisFiyatiTipi: string
  EskiMaliyet?: number | null
  YeniMaliyet?: number | null
  EskiSatisFiyati?: number | null
  YeniSatisFiyati?: number | null
  Kaynak: string
  OlusturanKullaniciId?: number | null
  OlusturmaTarihi: string
}

export const URUN_SATIS_FIYATI_TIPLERI = [
  { deger: 'Sabit', etiket: 'Sabit / Manuel' },
  { deger: 'Otomatik', etiket: 'Otomatik (güncel kur)' },
  { deger: 'MaliyetYuzdeKar', etiket: 'Maliyet üzerine % kâr' },
  { deger: 'MaliyetSabitKar', etiket: 'Maliyet üzerine sabit kâr' },
] as const

export const URUN_FIRE_TIPLERI = [
  { deger: 'Yok', etiket: 'Fire yok' },
  { deger: 'Yuzde', etiket: 'Yüzdesel' },
  { deger: 'GramBazli', etiket: 'Gram bazlı (sabit)' },
  { deger: 'Islem', etiket: 'İşlem / üretim bazlı (sabit)' },
] as const

export const URUN_FIRE_ASAMALARI = [
  { deger: 'Yok', etiket: 'Yok' },
  { deger: 'Alis', etiket: 'Alış' },
  { deger: 'Uretim', etiket: 'Üretim' },
  { deger: 'Stok', etiket: 'Stok' },
  { deger: 'Maliyet', etiket: 'Maliyet' },
  { deger: 'Satis', etiket: 'Satış' },
] as const

/** 1 karat = 0.2 gram — sunucudaki KaratGramKatsayisi ile aynı (C4). */
export const KARAT_GRAM_KATSAYISI = 0.2

/** Sunucunun üreteceği değerin önizlemesi — kaydedilen değer backend'de hesaplanır. */
export function netAltinGramOnizle(
  brutGram: number | null | undefined,
  tasGramToplam: number,
  digerBilesenGram: number | null | undefined,
): number | null {
  if (brutGram == null) return null
  const net = brutGram - tasGramToplam - (digerBilesenGram ?? 0)
  return Math.round(net * 10000) / 10000
}

/** Taş listesinin toplam gramı — Adet × Karat × 0.2 (önizleme; kesin değer sunucuda hesaplanır). */
export function tasGramToplamOnizle(taslar: { Adet: number; Karat?: number | null }[]): number {
  const toplam = taslar.reduce((t, s) => t + s.Adet * (s.Karat ?? 0) * KARAT_GRAM_KATSAYISI, 0)
  return Math.round(toplam * 10000) / 10000
}

export type UrunGrubu = {
  Id: number
  UstGrupId?: number | null
  Kod: string
  Ad: string
  SiraNo: number
  AktifMi: boolean
}

export type Maden = { Id: number; Kod: string; Ad: string; AktifMi: boolean }
export type Ayar = {
  Id: number
  MadenId: number
  Kod: string
  Ad: string
  Milyem?: number | null
  Aciklama?: string | null
  VarsayilanMi: boolean
  AktifMi: boolean
}
export type Birim = { Id: number; Kod: string; Ad: string; AktifMi: boolean }
export type Marka = { Id: number; Kod: string; Ad: string; AktifMi: boolean }
export type TasTanim = { Id: number; Kod: string; Ad: string; AktifMi: boolean }

export const URUN_TIPLERI = [
  { deger: 'Taki', etiket: 'Takı' },
  { deger: 'Kulce', etiket: 'Külçe' },
  { deger: 'Hurda', etiket: 'Hurda' },
  { deger: 'Maden', etiket: 'Maden' },
  { deger: 'Tas', etiket: 'Taş' },
  { deger: 'Sarf', etiket: 'Sarf' },
  { deger: 'Diger', etiket: 'Diğer' },
] as const

export const URUN_BARKOD_TIPLERI = [
  { deger: 'Ana', etiket: 'Ana' },
  { deger: 'Ek', etiket: 'Ek' },
  { deger: 'Etiket', etiket: 'Etiket' },
] as const

export type UrunFormSekme =
  | 'genel'
  | 'maden'
  | 'barkod'
  | 'tas'
  | 'bilesen'
  | 'varyant'
  | 'sertifika'
  | 'fiyat'
  | 'gorsel'
  | 'aciklama'

export const URUN_FORM_SEKMELER: { id: UrunFormSekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgiler' },
  { id: 'maden', etiket: 'Kuyumculuk Özellikleri' },
  { id: 'barkod', etiket: 'Barkodlar' },
  { id: 'tas', etiket: 'Taşlar' },
  { id: 'bilesen', etiket: 'Bileşenler' },
  { id: 'varyant', etiket: 'Varyantlar' },
  { id: 'sertifika', etiket: 'Sertifikalar' },
  { id: 'fiyat', etiket: 'Maliyet / Fiyat' },
  { id: 'gorsel', etiket: 'Görseller' },
  { id: 'aciklama', etiket: 'Açıklama' },
]

/** Kategori = UrunGrubu ağacının kök (UstGrupId=NULL) düğümü; Ürün Grubu = herhangi bir düğüm (C9). */
export function kategoriMi(grup: UrunGrubu): boolean {
  return grup.UstGrupId == null
}

export type UrunDetaySekme =
  | 'genel'
  | 'barkodlar'
  | 'taslar'
  | 'bilesenler'
  | 'varyantlar'
  | 'sertifikalar'
  | 'gorsel'
  | 'stok'
  | 'hareketler'

export const URUN_DETAY_SEKMELER: { id: UrunDetaySekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgiler' },
  { id: 'barkodlar', etiket: 'Barkodlar' },
  { id: 'taslar', etiket: 'Taş Bilgileri' },
  { id: 'bilesenler', etiket: 'Bileşenler' },
  { id: 'varyantlar', etiket: 'Varyantlar' },
  { id: 'sertifikalar', etiket: 'Sertifikalar' },
  { id: 'gorsel', etiket: 'Görsel' },
  { id: 'stok', etiket: 'Stok Bilgileri' },
  { id: 'hareketler', etiket: 'Hareketler' },
]

export function urunTipEtiket(tip: string): string {
  return URUN_TIPLERI.find((t) => t.deger === tip)?.etiket ?? tip
}

export function urunMetalBilgisiUygunMu(tip: string): boolean {
  return tip === 'Taki' || tip === 'Kulce' || tip === 'Hurda' || tip === 'Maden'
}

export function urunIscilikUygunMu(tip: string): boolean {
  return tip === 'Taki' || tip === 'Diger'
}

export function urunTasBilgisiUygunMu(tip: string): boolean {
  return tip === 'Taki' || tip === 'Tas' || tip === 'Diger'
}

/** Sunucunun üreteceği değerin önizlemesi — kaydedilen değer backend'de hesaplanır. */
export function hasGramOnizle(gram: number | null | undefined, milyem: number | null | undefined): number | null {
  if (gram == null || milyem == null) return null
  return Math.round(gram * milyem * 10000) / 10000
}
