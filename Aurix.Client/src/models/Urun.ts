/** Ürün UI modelleri (PascalCase — ekran tarafı). */

export type UrunListe = {
  Id: number
  UrunNo: string
  UrunAdi: string
  UrunTipi: string
  UrunGrubuId?: number | null
  UrunGrubuAdi?: string | null
  MadenId?: number | null
  MadenAdi?: string | null
  AyarId?: number | null
  AyarAdi?: string | null
  Gram?: number | null
  AnaBarkod?: string | null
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
  MarkaId?: number | null
  MarkaAdi?: string | null
  BirimId?: number | null
  BirimAdi?: string | null
  MadenId?: number | null
  MadenAdi?: string | null
  AyarId?: number | null
  AyarAdi?: string | null
  Gram?: number | null
  HasGram?: number | null
  IscilikTuru: string
  IscilikTutari?: number | null
  Aciklama: string
  MuhasebeKodu: string
  DisSistemId: string
  EntegrasyonDurumu: string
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
  Sertifikalar: UrunSertifika[]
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
  MarkaId?: number | null
  BirimId?: number | null
  MadenId?: number | null
  AyarId?: number | null
  Gram?: number | null
  HasGram?: number | null
  IscilikTuru?: string
  IscilikTutari?: number | null
  Aciklama?: string
  MuhasebeKodu?: string
  DisSistemId?: string
  EntegrasyonDurumu?: string
  Barkodlar?: UrunBarkodOlustur[]
  Taslar?: UrunTasOlustur[]
  Sertifikalar?: UrunSertifikaOlustur[]
}

export type UrunGuncelle = UrunOlustur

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

export const URUN_ENTEGRASYON_DURUMLARI = [
  { deger: 'Eslesmedi', etiket: 'Eşleşmedi' },
  { deger: 'Eslesti', etiket: 'Eşleşti' },
  { deger: 'Hata', etiket: 'Hata' },
] as const

export type UrunFormSekme =
  | 'genel'
  | 'maden'
  | 'barkod'
  | 'tas'
  | 'sertifika'
  | 'entegrasyon'
  | 'aciklama'

export const URUN_FORM_SEKMELER: { id: UrunFormSekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgiler' },
  { id: 'maden', etiket: 'Maden / Ağırlık' },
  { id: 'barkod', etiket: 'Barkodlar' },
  { id: 'tas', etiket: 'Taşlar' },
  { id: 'sertifika', etiket: 'Sertifikalar' },
  { id: 'entegrasyon', etiket: 'Entegrasyon' },
  { id: 'aciklama', etiket: 'Açıklama' },
]

export type UrunDetaySekme = 'genel' | 'barkodlar' | 'taslar' | 'sertifikalar' | 'stok' | 'hareketler'

export const URUN_DETAY_SEKMELER: { id: UrunDetaySekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgiler' },
  { id: 'barkodlar', etiket: 'Barkodlar' },
  { id: 'taslar', etiket: 'Taş Bilgileri' },
  { id: 'sertifikalar', etiket: 'Sertifikalar' },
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
