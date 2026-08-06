import type { FirmaDetay } from '../models/FirmaDetay'
import type { Firma, FirmaGuncelleIstek, FirmaOlusturIstek } from '../models/Firma'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery, type SayfalamaParametre } from './sayfalama'

type FirmaApiYaniti = {
  id?: number
  Id?: number
  firmaAdi?: string
  FirmaAdi?: string
  altAlanAdi?: string
  AltAlanAdi?: string
  veritabaniAdi?: string
  VeritabaniAdi?: string
  baglantiVarMi?: boolean
  BaglantiVarMi?: boolean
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
  baglantiVarMi: boolean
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
    BaglantiVarMi: Boolean(kayit.baglantiVarMi ?? kayit.BaglantiVarMi ?? false),
    AktifMi: Boolean(kayit.aktifMi ?? kayit.AktifMi ?? false),
    OlusturmaTarihi: String(kayit.olusturmaTarihi ?? kayit.OlusturmaTarihi ?? ''),
    LisansPaketAdi: kayit.lisansPaketAdi ?? kayit.LisansPaketAdi ?? null,
    LisansBitisTarihi: kayit.lisansBitisTarihi ?? kayit.LisansBitisTarihi ?? null,
    LisansAktifMi: kayit.lisansAktifMi ?? kayit.LisansAktifMi ?? null,
  }
}

async function yanitiOku(yanit: Response, hataMesaji: string): Promise<FirmaApiYaniti> {
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, hataMesaji))
  }

  return (await apiGovdeOku<FirmaApiYaniti>(yanit))
}

export type FirmaListeSonuc = {
  veriler: Firma[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  toplamSayfa: number
}

export async function firmalariGetir(
  filtre?: SayfalamaParametre & { arama?: string; aktifMi?: boolean },
): Promise<Firma[]> {
  const sonuc = await firmalariSayfaliGetir(filtre)
  return sonuc.veriler
}

export async function firmalariSayfaliGetir(
  filtre?: SayfalamaParametre & { arama?: string; aktifMi?: boolean },
): Promise<FirmaListeSonuc> {
  const q = sayfalamaQuery({
    sayfa: filtre?.sayfa ?? 1,
    sayfaBoyutu: filtre?.sayfaBoyutu ?? 100,
    arama: filtre?.arama,
    aktifMi: filtre?.aktifMi,
  })
  const yanit = await apiIstek(`/api/firma?${q}`)
  if (!yanit.ok) {
    throw new Error('Firmalar alınamadı.')
  }

  const ham = await apiGovdeOku(yanit)
  const sayfa = sayfalamaOku<FirmaApiYaniti>(ham as never)
  return {
    ...sayfa,
    veriler: sayfa.veriler.map(firmayaCevir),
  }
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

  const kayit = (await apiGovdeOku<FirmaDetayApiYaniti>(yanit))
  return {
    Id: kayit.id,
    Guid: kayit.guid,
    FirmaAdi: kayit.firmaAdi,
    AltAlanAdi: kayit.altAlanAdi,
    VeritabaniAdi: kayit.veritabaniAdi,
    BaglantiVarMi: kayit.baglantiVarMi,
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

export async function firmaSil(id: number): Promise<{ mesaj: string; veritabaniAdi: string }> {
  const yanit = await apiIstek(`/api/firma/${id}/sil`, {
    method: 'DELETE',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Firma silinemedi.'))
  }
  const ham = await apiGovdeOku<{
    mesaj?: string
    veritabaniAdi?: string
    Mesaj?: string
    VeritabaniAdi?: string
  }>(yanit)
  return {
    mesaj: ham?.mesaj ?? ham?.Mesaj ?? 'Firma kaydı silindi.',
    veritabaniAdi: ham?.veritabaniAdi ?? ham?.VeritabaniAdi ?? '',
  }
}
