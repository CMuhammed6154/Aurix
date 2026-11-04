import type {
  Ayar,
  Birim,
  Maden,
  Marka,
  TasTanim,
  Urun,
  UrunBarkod,
  UrunBarkodOlustur,
  UrunDetay,
  UrunGrubu,
  UrunGuncelle,
  UrunListe,
  UrunOlustur,
  UrunSertifika,
  UrunSertifikaGuncelle,
  UrunSertifikaOlustur,
  UrunTas,
  UrunTasOlustur,
} from '../models/Urun'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  urunNo: string
  urunAdi: string
  urunTipi: string
  urunGrubuId?: number | null
  urunGrubuAdi?: string | null
  madenId?: number | null
  madenAdi?: string | null
  ayarId?: number | null
  ayarAdi?: string | null
  gram?: number | null
  anaBarkod?: string | null
  aktifMi: boolean
}

type UrunApi = {
  id: number
  firmaId: number
  urunNo: string
  urunAdi: string
  urunTipi: string
  urunGrubuId?: number | null
  urunGrubuAdi?: string | null
  markaId?: number | null
  markaAdi?: string | null
  birimId?: number | null
  birimAdi?: string | null
  madenId?: number | null
  madenAdi?: string | null
  ayarId?: number | null
  ayarAdi?: string | null
  gram?: number | null
  hasGram?: number | null
  iscilikTuru: string
  iscilikTutari?: number | null
  aciklama: string
  muhasebeKodu: string
  disSistemId: string
  entegrasyonDurumu: string
  aktifMi: boolean
  olusturanKullaniciId: number
  olusturmaTarihi: string
  guncelleyenKullaniciId?: number | null
  guncellemeTarihi?: string | null
}

type BarkodApi = {
  id: number
  urunId: number
  barkod: string
  barkodTipi: string
  aktifMi: boolean
  olusturmaTarihi: string
}

type TasApi = {
  id: number
  urunId: number
  tasId: number
  tasAdi?: string | null
  adet: number
  karat?: number | null
  renk: string
  berraklik: string
  kesim: string
  aciklama: string
}

type SertifikaApi = {
  id: number
  urunId: number
  sertifikaNo: string
  sertifikaTuru: string
  sertifikaKurumu: string
  sertifikaTarihi?: string | null
  aciklama: string
  dosyaId?: string | null
  belgeAdi: string
  belgeUrl?: string | null
  aktifMi: boolean
  olusturmaTarihi: string
}

type DetayApi = {
  urun: UrunApi
  barkodlar: BarkodApi[]
  taslar: TasApi[]
  sertifikalar: SertifikaApi[]
}

function listeCevir(a: ListeApi): UrunListe {
  return {
    Id: a.id,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    UrunTipi: a.urunTipi,
    UrunGrubuId: a.urunGrubuId,
    UrunGrubuAdi: a.urunGrubuAdi,
    MadenId: a.madenId,
    MadenAdi: a.madenAdi,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    Gram: a.gram,
    AnaBarkod: a.anaBarkod,
    AktifMi: a.aktifMi,
  }
}

function urunCevir(a: UrunApi): Urun {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    UrunTipi: a.urunTipi,
    UrunGrubuId: a.urunGrubuId,
    UrunGrubuAdi: a.urunGrubuAdi,
    MarkaId: a.markaId,
    MarkaAdi: a.markaAdi,
    BirimId: a.birimId,
    BirimAdi: a.birimAdi,
    MadenId: a.madenId,
    MadenAdi: a.madenAdi,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    Gram: a.gram,
    HasGram: a.hasGram,
    IscilikTuru: a.iscilikTuru ?? '',
    IscilikTutari: a.iscilikTutari,
    Aciklama: a.aciklama ?? '',
    MuhasebeKodu: a.muhasebeKodu ?? '',
    DisSistemId: a.disSistemId ?? '',
    EntegrasyonDurumu: a.entegrasyonDurumu ?? 'Eslesmedi',
    AktifMi: a.aktifMi,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncelleyenKullaniciId: a.guncelleyenKullaniciId,
    GuncellemeTarihi: a.guncellemeTarihi,
  }
}

function barkodCevir(a: BarkodApi): UrunBarkod {
  return {
    Id: a.id,
    UrunId: a.urunId,
    Barkod: a.barkod,
    BarkodTipi: a.barkodTipi,
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

function tasCevir(a: TasApi): UrunTas {
  return {
    Id: a.id,
    UrunId: a.urunId,
    TasId: a.tasId,
    TasAdi: a.tasAdi,
    Adet: a.adet,
    Karat: a.karat,
    Renk: a.renk ?? '',
    Berraklik: a.berraklik ?? '',
    Kesim: a.kesim ?? '',
    Aciklama: a.aciklama ?? '',
  }
}

function sertifikaCevir(a: SertifikaApi): UrunSertifika {
  return {
    Id: a.id,
    UrunId: a.urunId,
    SertifikaNo: a.sertifikaNo,
    SertifikaTuru: a.sertifikaTuru ?? '',
    SertifikaKurumu: a.sertifikaKurumu ?? '',
    SertifikaTarihi: a.sertifikaTarihi ?? null,
    Aciklama: a.aciklama ?? '',
    DosyaId: a.dosyaId ?? null,
    BelgeAdi: a.belgeAdi ?? '',
    BelgeUrl: a.belgeUrl ?? null,
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

function olusturGovde(dto: UrunOlustur | UrunGuncelle) {
  return {
    urunAdi: dto.UrunAdi,
    urunTipi: dto.UrunTipi,
    urunGrubuId: dto.UrunGrubuId,
    markaId: dto.MarkaId,
    birimId: dto.BirimId,
    madenId: dto.MadenId,
    ayarId: dto.AyarId,
    gram: dto.Gram,
    hasGram: dto.HasGram,
    iscilikTuru: dto.IscilikTuru,
    iscilikTutari: dto.IscilikTutari,
    aciklama: dto.Aciklama,
    muhasebeKodu: dto.MuhasebeKodu,
    disSistemId: dto.DisSistemId,
    entegrasyonDurumu: dto.EntegrasyonDurumu,
    barkodlar: dto.Barkodlar?.map((b) => ({
      barkod: b.Barkod,
      barkodTipi: b.BarkodTipi,
      aktifMi: b.AktifMi ?? true,
    })),
    taslar: dto.Taslar?.map((t) => ({
      tasId: t.TasId,
      adet: t.Adet,
      karat: t.Karat,
      renk: t.Renk,
      berraklik: t.Berraklik,
      kesim: t.Kesim,
      aciklama: t.Aciklama,
    })),
    sertifikalar: dto.Sertifikalar?.map((s) => ({
      sertifikaNo: s.SertifikaNo,
      sertifikaTuru: s.SertifikaTuru,
      sertifikaKurumu: s.SertifikaKurumu,
      sertifikaTarihi: s.SertifikaTarihi,
      aciklama: s.Aciklama,
      dosyaId: s.DosyaId,
      belgeAdi: s.BelgeAdi,
      aktifMi: s.AktifMi ?? true,
    })),
  }
}

export async function urunleriGetir(filtre: {
  arama?: string
  urunNo?: string
  urunAdi?: string
  urunTipi?: string
  urunGrubuId?: number | null
  madenId?: number | null
  ayarId?: number | null
  aktifMi?: boolean | null
  sayfa?: number
  sayfaBoyutu?: number
}) {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    urunNo: filtre.urunNo,
    urunAdi: filtre.urunAdi,
    urunTipi: filtre.urunTipi,
    urunGrubuId: filtre.urunGrubuId,
    madenId: filtre.madenId,
    ayarId: filtre.ayarId,
    aktifMi: filtre.aktifMi,
  })
  const yanit = await apiIstek(`/api/urun?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürünler alınamadı.'))
  }
  const ham = await apiGovdeOku(yanit)
  const sayfa = sayfalamaOku<ListeApi>(ham as never)
  return {
    veriler: sayfa.veriler.map(listeCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    sayfaBoyutu: sayfa.sayfaBoyutu,
    toplamSayfa: sayfa.toplamSayfa,
  }
}

export async function urunGetir(id: number): Promise<UrunDetay> {
  const yanit = await apiIstek(`/api/urun/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün bulunamadı.'))
  }
  const a = await apiGovdeOku<DetayApi>(yanit)
  return {
    Urun: urunCevir(a.urun),
    Barkodlar: (a.barkodlar ?? []).map(barkodCevir),
    Taslar: (a.taslar ?? []).map(tasCevir),
    Sertifikalar: (a.sertifikalar ?? []).map(sertifikaCevir),
  }
}

export async function urunOlustur(dto: UrunOlustur): Promise<Urun> {
  const yanit = await apiIstek('/api/urun', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(olusturGovde(dto)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün oluşturulamadı.'))
  }
  return urunCevir(await apiGovdeOku<UrunApi>(yanit))
}

export async function urunGuncelle(id: number, dto: UrunGuncelle): Promise<Urun> {
  const yanit = await apiIstek(`/api/urun/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(olusturGovde(dto)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün güncellenemedi.'))
  }
  return urunCevir(await apiGovdeOku<UrunApi>(yanit))
}

export async function urunPasifYap(id: number): Promise<Urun> {
  const yanit = await apiIstek(`/api/urun/${id}/pasif`, { method: 'PATCH' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün pasife alınamadı.'))
  }
  return urunCevir(await apiGovdeOku<UrunApi>(yanit))
}

export async function urunAktifPasifAyarla(id: number, aktifMi: boolean): Promise<Urun> {
  const yanit = await apiIstek(`/api/urun/${id}/aktif-pasif`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ aktifMi }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün durumu güncellenemedi.'))
  }
  return urunCevir(await apiGovdeOku<UrunApi>(yanit))
}

export async function urunBarkodlariKaydet(
  urunId: number,
  barkodlar: UrunBarkodOlustur[],
): Promise<UrunBarkod[]> {
  const yanit = await apiIstek(`/api/urun/${urunId}/barkodlar`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(
      barkodlar.map((b) => ({
        barkod: b.Barkod,
        barkodTipi: b.BarkodTipi,
        aktifMi: b.AktifMi ?? true,
      })),
    ),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Barkodlar kaydedilemedi.'))
  }
  const liste = await apiGovdeOku<BarkodApi[]>(yanit)
  return (liste ?? []).map(barkodCevir)
}

export async function urunTaslariKaydet(
  urunId: number,
  taslar: UrunTasOlustur[],
): Promise<UrunTas[]> {
  const yanit = await apiIstek(`/api/urun/${urunId}/taslar`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(
      taslar.map((t) => ({
        tasId: t.TasId,
        adet: t.Adet,
        karat: t.Karat,
        renk: t.Renk,
        berraklik: t.Berraklik,
        kesim: t.Kesim,
        aciklama: t.Aciklama,
      })),
    ),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Taşlar kaydedilemedi.'))
  }
  const liste = await apiGovdeOku<TasApi[]>(yanit)
  return (liste ?? []).map(tasCevir)
}

export async function urunSertifikalariniGetir(
  urunId: number,
  aktifMi?: boolean | null,
): Promise<UrunSertifika[]> {
  const q = aktifMi == null ? '' : `?aktifMi=${aktifMi}`
  const yanit = await apiIstek(`/api/urun/${urunId}/sertifikalar${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Sertifikalar alınamadı.'))
  }
  const liste = await apiGovdeOku<SertifikaApi[]>(yanit)
  return (liste ?? []).map(sertifikaCevir)
}

export async function urunSertifikaEkle(
  urunId: number,
  dto: UrunSertifikaOlustur,
): Promise<UrunSertifika> {
  const yanit = await apiIstek(`/api/urun/${urunId}/sertifikalar`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      sertifikaNo: dto.SertifikaNo,
      sertifikaTuru: dto.SertifikaTuru,
      sertifikaKurumu: dto.SertifikaKurumu,
      sertifikaTarihi: dto.SertifikaTarihi,
      aciklama: dto.Aciklama,
      dosyaId: dto.DosyaId,
      belgeAdi: dto.BelgeAdi,
      aktifMi: dto.AktifMi ?? true,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Sertifika eklenemedi.'))
  }
  return sertifikaCevir(await apiGovdeOku<SertifikaApi>(yanit))
}

export async function urunSertifikaGuncelle(
  urunId: number,
  sertifikaId: number,
  dto: UrunSertifikaGuncelle,
): Promise<UrunSertifika> {
  const yanit = await apiIstek(`/api/urun/${urunId}/sertifikalar/${sertifikaId}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      sertifikaNo: dto.SertifikaNo,
      sertifikaTuru: dto.SertifikaTuru,
      sertifikaKurumu: dto.SertifikaKurumu,
      sertifikaTarihi: dto.SertifikaTarihi,
      aciklama: dto.Aciklama,
      dosyaId: dto.DosyaId,
      belgeAdi: dto.BelgeAdi,
      dosyaGuncelle: dto.DosyaGuncelle ?? true,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Sertifika güncellenemedi.'))
  }
  return sertifikaCevir(await apiGovdeOku<SertifikaApi>(yanit))
}

export async function urunSertifikaPasifYap(
  urunId: number,
  sertifikaId: number,
): Promise<UrunSertifika> {
  const yanit = await apiIstek(`/api/urun/${urunId}/sertifikalar/${sertifikaId}/pasif`, {
    method: 'POST',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Sertifika pasife alınamadı.'))
  }
  return sertifikaCevir(await apiGovdeOku<SertifikaApi>(yanit))
}

async function tanimListeGetir<TApi, TUi>(
  yol: string,
  cevir: (a: TApi) => TUi,
): Promise<TUi[]> {
  const yanit = await apiIstek(yol)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Tanımlar alınamadı.'))
  }
  const liste = await apiGovdeOku<TApi[]>(yanit)
  return (liste ?? []).map(cevir)
}

export function urunGruplariniGetir(aktifMi: boolean | null = true) {
  const q = aktifMi == null ? '' : `?aktifMi=${aktifMi}`
  return tanimListeGetir<{ id: number; ustGrupId?: number | null; kod: string; ad: string; siraNo: number; aktifMi: boolean }, UrunGrubu>(
    `/api/urun/tanimlar/gruplar${q}`,
    (a) => ({
      Id: a.id,
      UstGrupId: a.ustGrupId,
      Kod: a.kod,
      Ad: a.ad,
      SiraNo: a.siraNo,
      AktifMi: a.aktifMi,
    }),
  )
}

export function madenleriGetir(aktifMi = true) {
  return tanimListeGetir<{ id: number; kod: string; ad: string; aktifMi: boolean }, Maden>(
    `/api/urun/tanimlar/madenler?aktifMi=${aktifMi}`,
    (a) => ({ Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }),
  )
}

export function ayarlariGetir(madenId?: number | null, aktifMi = true) {
  const q = new URLSearchParams({ aktifMi: String(aktifMi) })
  if (madenId) q.set('madenId', String(madenId))
  return tanimListeGetir<
    { id: number; madenId: number; kod: string; ad: string; milyem?: number | null; aktifMi: boolean },
    Ayar
  >(`/api/urun/tanimlar/ayarlar?${q}`, (a) => ({
    Id: a.id,
    MadenId: a.madenId,
    Kod: a.kod,
    Ad: a.ad,
    Milyem: a.milyem,
    AktifMi: a.aktifMi,
  }))
}

export function birimleriGetir(aktifMi = true) {
  return tanimListeGetir<{ id: number; kod: string; ad: string; aktifMi: boolean }, Birim>(
    `/api/urun/tanimlar/birimler?aktifMi=${aktifMi}`,
    (a) => ({ Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }),
  )
}

export function markalariGetir(aktifMi: boolean | null = true) {
  const q = aktifMi == null ? '' : `?aktifMi=${aktifMi}`
  return tanimListeGetir<{ id: number; kod: string; ad: string; aktifMi: boolean }, Marka>(
    `/api/urun/tanimlar/markalar${q}`,
    (a) => ({ Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }),
  )
}

export async function markaOlustur(istek: {
  Ad: string
  Kod?: string
}): Promise<Marka> {
  const yanit = await apiIstek('/api/urun/tanimlar/markalar', {
    method: 'POST',
    body: JSON.stringify({ ad: istek.Ad, kod: istek.Kod ?? '' }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Marka eklenemedi.'))
  }
  const a = await apiGovdeOku<{ id: number; kod: string; ad: string; aktifMi: boolean }>(yanit)
  return { Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }
}

export async function markaGuncelle(
  id: number,
  istek: { Ad: string; Kod?: string; AktifMi: boolean },
): Promise<Marka> {
  const yanit = await apiIstek(`/api/urun/tanimlar/markalar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      ad: istek.Ad,
      kod: istek.Kod ?? '',
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Marka güncellenemedi.'))
  }
  const a = await apiGovdeOku<{ id: number; kod: string; ad: string; aktifMi: boolean }>(yanit)
  return { Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }
}

export async function urunGrubuOlustur(istek: {
  Ad: string
  Kod?: string
  UstGrupId?: number | null
  SiraNo?: number
}): Promise<UrunGrubu> {
  const yanit = await apiIstek('/api/urun/tanimlar/gruplar', {
    method: 'POST',
    body: JSON.stringify({
      ad: istek.Ad,
      kod: istek.Kod ?? '',
      ustGrupId: istek.UstGrupId ?? null,
      siraNo: istek.SiraNo ?? 0,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün grubu eklenemedi.'))
  }
  const a = await apiGovdeOku<{
    id: number
    ustGrupId?: number | null
    kod: string
    ad: string
    siraNo: number
    aktifMi: boolean
  }>(yanit)
  return {
    Id: a.id,
    UstGrupId: a.ustGrupId ?? null,
    Kod: a.kod,
    Ad: a.ad,
    SiraNo: a.siraNo,
    AktifMi: a.aktifMi,
  }
}

export async function urunGrubuGuncelle(
  id: number,
  istek: {
    Ad: string
    Kod?: string
    UstGrupId?: number | null
    SiraNo?: number
    AktifMi: boolean
  },
): Promise<UrunGrubu> {
  const yanit = await apiIstek(`/api/urun/tanimlar/gruplar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      ad: istek.Ad,
      kod: istek.Kod ?? '',
      ustGrupId: istek.UstGrupId ?? null,
      siraNo: istek.SiraNo ?? 0,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ürün grubu güncellenemedi.'))
  }
  const a = await apiGovdeOku<{
    id: number
    ustGrupId?: number | null
    kod: string
    ad: string
    siraNo: number
    aktifMi: boolean
  }>(yanit)
  return {
    Id: a.id,
    UstGrupId: a.ustGrupId ?? null,
    Kod: a.kod,
    Ad: a.ad,
    SiraNo: a.siraNo,
    AktifMi: a.aktifMi,
  }
}

export function tasTurleriniGetir(aktifMi = true) {
  return tanimListeGetir<{ id: number; kod: string; ad: string; aktifMi: boolean }, TasTanim>(
    `/api/urun/tanimlar/tas-turleri?aktifMi=${aktifMi}`,
    (a) => ({ Id: a.id, Kod: a.kod, Ad: a.ad, AktifMi: a.aktifMi }),
  )
}
