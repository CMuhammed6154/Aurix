import type {
  Kasa,
  KasaGuncelle,
  KasaHareket,
  KasaHareketListe,
  KasaHareketOlustur,
  KasaListe,
  KasaOlustur,
  KasaTransfer,
} from '../models/Kasa'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  subeId: number
  subeAdi?: string | null
  kasaAdi: string
  kasaKodu: string
  paraBirimi: string
  bakiye: number
  aktifMi: boolean
}

type KasaApi = ListeApi & {
  firmaId: number
  aciklama: string
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
}

type HareketListeApi = {
  id: number
  kasaId: number
  kasaAdi?: string | null
  subeId: number
  subeAdi?: string | null
  hareketTipi: string
  tutar: number
  paraBirimi: string
  oncekiBakiye: number
  sonrakiBakiye: number
  cariId?: number | null
  cariAdi?: string | null
  kaynakTipi: string
  kaynakId?: number | null
  ilgiliHareketId?: number | null
  hareketTarihi: string
  aciklama: string
  olusturanKullaniciId: number
}

type HareketApi = HareketListeApi & {
  firmaId: number
  olusturmaTarihi: string
}

function listeCevir(a: ListeApi): KasaListe {
  return {
    Id: a.id,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    KasaAdi: a.kasaAdi,
    KasaKodu: a.kasaKodu,
    ParaBirimi: a.paraBirimi,
    Bakiye: a.bakiye,
    AktifMi: a.aktifMi,
  }
}

function kasaCevir(a: KasaApi): Kasa {
  return {
    ...listeCevir(a),
    FirmaId: a.firmaId,
    Aciklama: a.aciklama ?? '',
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
  }
}

function hareketListeCevir(a: HareketListeApi): KasaHareketListe {
  return {
    Id: a.id,
    KasaId: a.kasaId,
    KasaAdi: a.kasaAdi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    HareketTipi: a.hareketTipi,
    Tutar: a.tutar,
    ParaBirimi: a.paraBirimi,
    OncekiBakiye: a.oncekiBakiye,
    SonrakiBakiye: a.sonrakiBakiye,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    KaynakTipi: a.kaynakTipi,
    KaynakId: a.kaynakId,
    IlgiliHareketId: a.ilgiliHareketId,
    HareketTarihi: a.hareketTarihi,
    Aciklama: a.aciklama ?? '',
    OlusturanKullaniciId: a.olusturanKullaniciId,
  }
}

function hareketCevir(a: HareketApi): KasaHareket {
  return {
    ...hareketListeCevir(a),
    FirmaId: a.firmaId,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

export async function kasalariGetir(filtre: {
  arama?: string
  subeId?: number | null
  paraBirimi?: string
  aktifMi?: boolean | null
  sayfa?: number
  sayfaBoyutu?: number
}) {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    subeId: filtre.subeId,
    paraBirimi: filtre.paraBirimi,
    aktifMi: filtre.aktifMi,
  })
  const yanit = await apiIstek(`/api/kasa?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa listesi alınamadı.'))
  }
  const sayfa = sayfalamaOku<ListeApi>(await apiGovdeOku(yanit))
  return { ...sayfa, veriler: sayfa.veriler.map(listeCevir) }
}

export async function kasaGetir(id: number): Promise<Kasa> {
  const yanit = await apiIstek(`/api/kasa/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa alınamadı.'))
  }
  return kasaCevir(await apiGovdeOku<KasaApi>(yanit))
}

export async function kasaOlustur(dto: KasaOlustur): Promise<Kasa> {
  const yanit = await apiIstek('/api/kasa', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      subeId: dto.SubeId,
      kasaAdi: dto.KasaAdi,
      kasaKodu: dto.KasaKodu,
      paraBirimi: dto.ParaBirimi,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa oluşturulamadı.'))
  }
  return kasaCevir(await apiGovdeOku<KasaApi>(yanit))
}

export async function kasaGuncelle(id: number, dto: KasaGuncelle): Promise<Kasa> {
  const yanit = await apiIstek(`/api/kasa/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      kasaAdi: dto.KasaAdi,
      kasaKodu: dto.KasaKodu,
      aciklama: dto.Aciklama?.trim() || null,
      aktifMi: dto.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa güncellenemedi.'))
  }
  return kasaCevir(await apiGovdeOku<KasaApi>(yanit))
}

export async function kasaHareketleriGetir(filtre: {
  kasaId?: number | null
  subeId?: number | null
  hareketTipi?: string
  cariId?: number | null
  paraBirimi?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  sayfa?: number
  sayfaBoyutu?: number
}) {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    kasaId: filtre.kasaId,
    subeId: filtre.subeId,
    hareketTipi: filtre.hareketTipi,
    cariId: filtre.cariId,
    paraBirimi: filtre.paraBirimi,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
  })
  const yanit = await apiIstek(`/api/kasa/hareketler?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa hareketleri alınamadı.'))
  }
  const sayfa = sayfalamaOku<HareketListeApi>(await apiGovdeOku(yanit))
  return { ...sayfa, veriler: sayfa.veriler.map(hareketListeCevir) }
}

export async function kasaHareketOlustur(dto: KasaHareketOlustur): Promise<KasaHareket> {
  const yanit = await apiIstek('/api/kasa/hareketler', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      kasaId: dto.KasaId,
      hareketTipi: dto.HareketTipi,
      tutar: dto.Tutar,
      hareketTarihi: dto.HareketTarihi,
      cariId: dto.CariId ?? null,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa hareketi kaydedilemedi.'))
  }
  return hareketCevir(await apiGovdeOku<HareketApi>(yanit))
}

export async function kasaTransferYap(dto: KasaTransfer): Promise<{
  CikisHareket: KasaHareket
  GirisHareket: KasaHareket
}> {
  const yanit = await apiIstek('/api/kasa/transfer', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      kaynakKasaId: dto.KaynakKasaId,
      hedefKasaId: dto.HedefKasaId,
      tutar: dto.Tutar,
      hareketTarihi: dto.HareketTarihi,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kasa transferi kaydedilemedi.'))
  }
  const govde = await apiGovdeOku<{ cikisHareket: HareketApi; girisHareket: HareketApi }>(yanit)
  return {
    CikisHareket: hareketCevir(govde.cikisHareket),
    GirisHareket: hareketCevir(govde.girisHareket),
  }
}
