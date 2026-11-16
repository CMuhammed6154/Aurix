import type {
  BankaHesap,
  BankaHesapGuncelle,
  BankaHareket,
  BankaHareketListe,
  BankaHareketOlustur,
  BankaHesapListe,
  BankaHesapOlustur,
  BankaTransfer,
} from '../models/Banka'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  subeId: number
  subeAdi?: string | null
  bankaAdi: string
  hesapAdi: string
  iban: string
  paraBirimi: string
  bakiye: number
  aktifMi: boolean
}

type HesapApi = ListeApi & {
  firmaId: number
  bankaSubeAdi: string
  bankaSubeKodu: string
  hesapNo: string
  aciklama: string
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
}

type HareketListeApi = {
  id: number
  bankaHesapId: number
  hesapAdi?: string | null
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

function listeCevir(a: ListeApi): BankaHesapListe {
  return {
    Id: a.id,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    BankaAdi: a.bankaAdi,
    HesapAdi: a.hesapAdi,
    Iban: a.iban,
    ParaBirimi: a.paraBirimi,
    Bakiye: a.bakiye,
    AktifMi: a.aktifMi,
  }
}

function hesapCevir(a: HesapApi): BankaHesap {
  return {
    ...listeCevir(a),
    FirmaId: a.firmaId,
    BankaSubeAdi: a.bankaSubeAdi ?? '',
    BankaSubeKodu: a.bankaSubeKodu ?? '',
    HesapNo: a.hesapNo ?? '',
    Aciklama: a.aciklama ?? '',
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
  }
}

function hareketListeCevir(a: HareketListeApi): BankaHareketListe {
  return {
    Id: a.id,
    BankaHesapId: a.bankaHesapId,
    HesapAdi: a.hesapAdi,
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

function hareketCevir(a: HareketApi): BankaHareket {
  return {
    ...hareketListeCevir(a),
    FirmaId: a.firmaId,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

export async function bankaHesaplariGetir(filtre: {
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
  const yanit = await apiIstek(`/api/banka?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hesabı listesi alınamadı.'))
  }
  const sayfa = sayfalamaOku<ListeApi>(await apiGovdeOku(yanit))
  return { ...sayfa, veriler: sayfa.veriler.map(listeCevir) }
}

export async function bankaHesabiGetir(id: number): Promise<BankaHesap> {
  const yanit = await apiIstek(`/api/banka/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hesabı alınamadı.'))
  }
  return hesapCevir(await apiGovdeOku<HesapApi>(yanit))
}

export async function bankaHesabiOlustur(dto: BankaHesapOlustur): Promise<BankaHesap> {
  const yanit = await apiIstek('/api/banka', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      subeId: dto.SubeId,
      bankaAdi: dto.BankaAdi,
      bankaSubeAdi: dto.BankaSubeAdi?.trim() || null,
      bankaSubeKodu: dto.BankaSubeKodu?.trim() || null,
      hesapAdi: dto.HesapAdi,
      iban: dto.Iban,
      hesapNo: dto.HesapNo?.trim() || null,
      paraBirimi: dto.ParaBirimi,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hesabı oluşturulamadı.'))
  }
  return hesapCevir(await apiGovdeOku<HesapApi>(yanit))
}

export async function bankaHesabiGuncelle(id: number, dto: BankaHesapGuncelle): Promise<BankaHesap> {
  const yanit = await apiIstek(`/api/banka/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      bankaAdi: dto.BankaAdi,
      bankaSubeAdi: dto.BankaSubeAdi?.trim() || null,
      bankaSubeKodu: dto.BankaSubeKodu?.trim() || null,
      hesapAdi: dto.HesapAdi,
      iban: dto.Iban,
      hesapNo: dto.HesapNo?.trim() || null,
      aciklama: dto.Aciklama?.trim() || null,
      aktifMi: dto.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hesabı güncellenemedi.'))
  }
  return hesapCevir(await apiGovdeOku<HesapApi>(yanit))
}

export async function bankaHareketleriGetir(filtre: {
  bankaHesapId?: number | null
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
    bankaHesapId: filtre.bankaHesapId,
    subeId: filtre.subeId,
    hareketTipi: filtre.hareketTipi,
    cariId: filtre.cariId,
    paraBirimi: filtre.paraBirimi,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
  })
  const yanit = await apiIstek(`/api/banka/hareketler?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hareketleri alınamadı.'))
  }
  const sayfa = sayfalamaOku<HareketListeApi>(await apiGovdeOku(yanit))
  return { ...sayfa, veriler: sayfa.veriler.map(hareketListeCevir) }
}

export async function bankaHareketOlustur(dto: BankaHareketOlustur): Promise<BankaHareket> {
  const yanit = await apiIstek('/api/banka/hareketler', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      bankaHesapId: dto.BankaHesapId,
      hareketTipi: dto.HareketTipi,
      tutar: dto.Tutar,
      hareketTarihi: dto.HareketTarihi,
      cariId: dto.CariId ?? null,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka hareketi kaydedilemedi.'))
  }
  return hareketCevir(await apiGovdeOku<HareketApi>(yanit))
}

export async function bankaTransferYap(dto: BankaTransfer): Promise<{
  CikisHareket: BankaHareket
  GirisHareket: BankaHareket
}> {
  const yanit = await apiIstek('/api/banka/transfer', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      kaynakHesapId: dto.KaynakHesapId,
      hedefHesapId: dto.HedefHesapId,
      tutar: dto.Tutar,
      hareketTarihi: dto.HareketTarihi,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Banka transferi kaydedilemedi.'))
  }
  const govde = await apiGovdeOku<{ cikisHareket: HareketApi; girisHareket: HareketApi }>(yanit)
  return {
    CikisHareket: hareketCevir(govde.cikisHareket),
    GirisHareket: hareketCevir(govde.girisHareket),
  }
}
