export const TAMIR_DURUMLARI = [
  { deger: 'Beklemede', etiket: 'Beklemede' },
  { deger: 'Islemde', etiket: 'İşlemde' },
  { deger: 'Tamamlandi', etiket: 'Tamamlandı' },
  { deger: 'TeslimeHazir', etiket: 'Teslime Hazır' },
  { deger: 'TeslimEdildi', etiket: 'Teslim Edildi' },
  { deger: 'Iptal', etiket: 'İptal' },
] as const

export type TamirDurum = (typeof TAMIR_DURUMLARI)[number]['deger']

export type TamirListe = {
  Id: number
  TamirNo: string
  CariId: number
  CariAdi?: string | null
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  SubeId: number
  SubeAdi?: string | null
  KabulTarihi: string
  TahminiTeslimTarihi?: string | null
  Maliyet?: number | null
  MusteriFiyati?: number | null
  Durum: string
}

export type Tamir = {
  Id: number
  FirmaId: number
  SubeId: number
  SubeAdi?: string | null
  TamirNo: string
  CariId: number
  CariAdi?: string | null
  CariKodu?: string | null
  UrunId: number
  UrunNo?: string | null
  UrunAdi?: string | null
  UrunTipi?: string | null
  MadenAdi?: string | null
  AyarAdi?: string | null
  Gram?: number | null
  KabulTarihi: string
  TeslimAlmaAciklamasi: string
  YapilacakIslem: string
  TahminiTeslimTarihi?: string | null
  Maliyet?: number | null
  MusteriFiyati?: number | null
  Durum: string
  TeslimTarihi?: string | null
  TeslimAciklamasi: string
  Aciklama: string
  AktifMi: boolean
  OlusturmaTarihi: string
  GuncellemeTarihi?: string | null
}

export type TamirOlustur = {
  CariId: number
  UrunId: number
  SubeId: number
  KabulTarihi: string
  TeslimAlmaAciklamasi?: string
  YapilacakIslem?: string
  TahminiTeslimTarihi?: string | null
  Maliyet?: number | null
  MusteriFiyati?: number | null
  Aciklama?: string
}

export type TamirGuncelle = {
  KabulTarihi: string
  TeslimAlmaAciklamasi?: string
  YapilacakIslem?: string
  TahminiTeslimTarihi?: string | null
  Maliyet?: number | null
  MusteriFiyati?: number | null
  Aciklama?: string
}

export type TamirDurumGuncelle = {
  Durum: string
}

export type TamirTeslim = {
  TeslimTarihi: string
  TeslimAciklamasi?: string
}

export function tamirDurumEtiket(durum: string): string {
  return TAMIR_DURUMLARI.find((d) => d.deger === durum)?.etiket ?? durum
}

export function tamirKapaliMi(durum: string): boolean {
  return durum === 'TeslimEdildi' || durum === 'Iptal'
}

/** Durum akışında sonraki adımlar (İptal ayrı). */
export function tamirSonrakiDurumlar(mevcut: string): string[] {
  const akis: Record<string, string[]> = {
    Beklemede: ['Islemde', 'Iptal'],
    Islemde: ['Tamamlandi', 'Beklemede', 'Iptal'],
    Tamamlandi: ['TeslimeHazir', 'Islemde', 'Iptal'],
    TeslimeHazir: ['Tamamlandi', 'Iptal'],
  }
  return akis[mevcut] ?? []
}
