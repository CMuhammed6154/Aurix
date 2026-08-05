import type { FirmaDetay } from '../models/FirmaDetay'
import type { Firma, FirmaGuncelleIstek, FirmaOlusturIstek } from '../models/Firma'
import { apiIstek } from './apiIstemci'

type FirmaApiYaniti = {
  id?: number
  Id?: number
  firmaAdi?: string
  FirmaAdi?: string
  altAlanAdi?: string
  AltAlanAdi?: string
  veritabaniAdi?: string
  VeritabaniAdi?: string
  sifreliBaglantiBilgisi?: string | null
  SifreliBaglantiBilgisi?: string | null
  aktifMi?: boolean
  AktifMi?: boolean
  olusturmaTarihi?: string
  OlusturmaTarihi?: string
  lisansPaketAdi?: string | null
  LisansPaketAdi?: string | null
  lisansBitisTarihi?: string | null
  LisansBitisTarihi?: string | null
  lisansAktifMi?: boolean | null
  LisansAktifMi?: boolean | null
}

type FirmaDetayApiYaniti = {
  id: number
  guid: string
  firmaAdi: string
  altAlanAdi: string
  veritabaniAdi: string
  baglantiBilgisiVarMi: boolean
  aktifMi: boolean
  olusturmaTarihi: string
  lisanslar: {
    id: number
    paketAdi: string
    baslangicTarihi: string
    bitisTarihi: string
    maxSubeSayisi: number
    aktifMi: boolean
  }[]
  subeler: {
    id: number
    guid: string
    firmaId: number
    subeAdi: string
    subeKodu?: string
    yetkiliKisi?: string
    telefon: string
    email?: string
    adres: string
    il?: string
    ilce?: string
    postaKodu?: string
    vergiDairesi?: string
    vergiNo?: string
    aktifMi: boolean
    olusturmaTarihi: string
    guncellemeTarihi?: string | null
  }[]
}

function firmayaCevir(kayit: FirmaApiYaniti): Firma {
  return {
    Id: Number(kayit.id ?? kayit.Id ?? 0),
    FirmaAdi: String(kayit.firmaAdi ?? kayit.FirmaAdi ?? ''),
    AltAlanAdi: String(kayit.altAlanAdi ?? kayit.AltAlanAdi ?? ''),
    VeritabaniAdi: String(kayit.veritabaniAdi ?? kayit.VeritabaniAdi ?? ''),
    SifreliBaglantiBilgisi: kayit.sifreliBaglantiBilgisi ?? kayit.SifreliBaglantiBilgisi ?? null,
    AktifMi: Boolean(kayit.aktifMi ?? kayit.AktifMi ?? false),
    OlusturmaTarihi: String(kayit.olusturmaTarihi ?? kayit.OlusturmaTarihi ?? ''),
    LisansPaketAdi: kayit.lisansPaketAdi ?? kayit.LisansPaketAdi ?? null,
    LisansBitisTarihi: kayit.lisansBitisTarihi ?? kayit.LisansBitisTarihi ?? null,
    LisansAktifMi: kayit.lisansAktifMi ?? kayit.LisansAktifMi ?? null,
  }
}

async function yanitiOku(yanit: Response, hataMesaji: string): Promise<FirmaApiYaniti> {
  if (!yanit.ok) {
    const metin = await yanit.text()
    throw new Error(metin || hataMesaji)
  }

  return (await yanit.json()) as FirmaApiYaniti
}

export async function firmalariGetir(): Promise<Firma[]> {
  const yanit = await apiIstek('/api/firma')
  if (!yanit.ok) {
    throw new Error('Firmalar alınamadı.')
  }

  const veri = (await yanit.json()) as FirmaApiYaniti[]
  return veri.map(firmayaCevir)
}

export async function firmaGetir(id: number): Promise<Firma> {
  const yanit = await apiIstek(`/api/firma/${id}`)
  const kayit = await yanitiOku(yanit, 'Firma detayı alınamadı.')
  return firmayaCevir(kayit)
}

export async function firmaDetayGetir(id: number): Promise<FirmaDetay> {
  const yanit = await apiIstek(`/api/firma/${id}/detay`)
  if (!yanit.ok) {
    const metin = await yanit.text()
    throw new Error(metin || 'Firma detayı alınamadı.')
  }

  const kayit = (await yanit.json()) as FirmaDetayApiYaniti
  return {
    Id: kayit.id,
    Guid: kayit.guid,
    FirmaAdi: kayit.firmaAdi,
    AltAlanAdi: kayit.altAlanAdi,
    VeritabaniAdi: kayit.veritabaniAdi,
    BaglantiBilgisiVarMi: kayit.baglantiBilgisiVarMi,
    AktifMi: kayit.aktifMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    Lisanslar: (kayit.lisanslar ?? []).map((l) => ({
      Id: l.id,
      PaketAdi: l.paketAdi,
      BaslangicTarihi: l.baslangicTarihi,
      BitisTarihi: l.bitisTarihi,
      MaxSubeSayisi: l.maxSubeSayisi,
      AktifMi: l.aktifMi,
    })),
    Subeler: (kayit.subeler ?? []).map((s) => ({
      Id: s.id,
      Guid: s.guid,
      FirmaId: s.firmaId,
      SubeAdi: s.subeAdi,
      SubeKodu: s.subeKodu ?? '',
      YetkiliKisi: s.yetkiliKisi ?? '',
      Telefon: s.telefon ?? '',
      Email: s.email ?? '',
      Adres: s.adres ?? '',
      Il: s.il ?? '',
      Ilce: s.ilce ?? '',
      PostaKodu: s.postaKodu ?? '',
      VergiDairesi: s.vergiDairesi ?? '',
      VergiNo: s.vergiNo ?? '',
      AktifMi: s.aktifMi,
      OlusturmaTarihi: s.olusturmaTarihi,
      GuncellemeTarihi: s.guncellemeTarihi ?? null,
    })),
  }
}

export async function firmaOlustur(istek: FirmaOlusturIstek): Promise<Firma> {
  const yanit = await apiIstek('/api/firma', {
    method: 'POST',
    body: JSON.stringify({
      firmaAdi: istek.FirmaAdi,
      altAlanAdi: istek.AltAlanAdi,
      lisansPaketiId: istek.LisansPaketiId,
      ilkSubeAdi: istek.IlkSubeAdi,
      yoneticiAdSoyad: istek.YoneticiAdSoyad,
      yoneticiEmail: istek.YoneticiEmail,
      yoneticiSifre: istek.YoneticiSifre,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Firma oluşturulamadı.')
  return firmayaCevir(kayit)
}

export async function firmaGuncelle(id: number, istek: FirmaGuncelleIstek): Promise<Firma> {
  const yanit = await apiIstek(`/api/firma/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      firmaAdi: istek.FirmaAdi,
      altAlanAdi: istek.AltAlanAdi,
      veritabaniAdi: istek.VeritabaniAdi,
      aktifMi: istek.AktifMi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Firma güncellenemedi.')
  return firmayaCevir(kayit)
}

export async function firmaPasifYap(id: number): Promise<Firma> {
  const yanit = await apiIstek(`/api/firma/${id}`, {
    method: 'DELETE',
  })

  const kayit = await yanitiOku(yanit, 'Firma pasif yapılamadı.')
  return firmayaCevir(kayit)
}

export async function firmaAktifYap(id: number): Promise<Firma> {
  const yanit = await apiIstek(`/api/firma/${id}/aktif`, {
    method: 'PUT',
  })

  const kayit = await yanitiOku(yanit, 'Firma aktif yapılamadı.')
  return firmayaCevir(kayit)
}
