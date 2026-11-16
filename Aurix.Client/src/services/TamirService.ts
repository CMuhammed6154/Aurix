import type {
  Tamir,
  TamirDurumGuncelle,
  TamirGuncelle,
  TamirListe,
  TamirOlustur,
  TamirTeslim,
} from '../models/Tamir'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery, type SayfalamaYanit } from './sayfalama'

type ListeApi = {
  id: number
  tamirNo: string
  cariId: number
  cariAdi?: string | null
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  subeId: number
  subeAdi?: string | null
  kabulTarihi: string
  tahminiTeslimTarihi?: string | null
  maliyet?: number | null
  musteriFiyati?: number | null
  durum: string
}

type TamirApi = {
  id: number
  firmaId: number
  subeId: number
  subeAdi?: string | null
  tamirNo: string
  cariId: number
  cariAdi?: string | null
  cariKodu?: string | null
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  urunTipi?: string | null
  madenAdi?: string | null
  ayarAdi?: string | null
  gram?: number | null
  kabulTarihi: string
  teslimAlmaAciklamasi: string
  yapilacakIslem: string
  tahminiTeslimTarihi?: string | null
  maliyet?: number | null
  musteriFiyati?: number | null
  durum: string
  teslimTarihi?: string | null
  teslimAciklamasi: string
  aciklama: string
  aktifMi: boolean
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
}

function listeCevir(a: ListeApi): TamirListe {
  return {
    Id: a.id,
    TamirNo: a.tamirNo,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    KabulTarihi: a.kabulTarihi,
    TahminiTeslimTarihi: a.tahminiTeslimTarihi,
    Maliyet: a.maliyet,
    MusteriFiyati: a.musteriFiyati,
    Durum: a.durum,
  }
}

function tamirCevir(a: TamirApi): Tamir {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    TamirNo: a.tamirNo,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    CariKodu: a.cariKodu,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    UrunTipi: a.urunTipi,
    MadenAdi: a.madenAdi,
    AyarAdi: a.ayarAdi,
    Gram: a.gram,
    KabulTarihi: a.kabulTarihi,
    TeslimAlmaAciklamasi: a.teslimAlmaAciklamasi ?? '',
    YapilacakIslem: a.yapilacakIslem ?? '',
    TahminiTeslimTarihi: a.tahminiTeslimTarihi,
    Maliyet: a.maliyet,
    MusteriFiyati: a.musteriFiyati,
    Durum: a.durum,
    TeslimTarihi: a.teslimTarihi,
    TeslimAciklamasi: a.teslimAciklamasi ?? '',
    Aciklama: a.aciklama ?? '',
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
  }
}

function tarihGun(iso: string | null | undefined): string {
  if (!iso) return ''
  return iso.slice(0, 10)
}

export async function tamirleriGetir(filtre: {
  arama?: string
  durum?: string
  subeId?: number
  cariId?: number
  kabulBaslangic?: string
  kabulBitis?: string
  sayfa?: number
  sayfaBoyutu?: number
}): Promise<{
  veriler: TamirListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
}> {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    durum: filtre.durum,
    subeId: filtre.subeId,
    cariId: filtre.cariId,
    kabulBaslangic: filtre.kabulBaslangic,
    kabulBitis: filtre.kabulBitis,
  })
  const yanit = await apiIstek(`/api/tamir?${q}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir listesi alınamadı.'))
  const govde = await apiGovdeOku<SayfalamaYanit<ListeApi> | ListeApi[]>(yanit)
  const sayfa = sayfalamaOku<ListeApi>(govde)
  return {
    veriler: (sayfa.veriler ?? []).map(listeCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    toplamSayfa: sayfa.toplamSayfa,
  }
}

export async function tamirGetir(id: number): Promise<Tamir> {
  const yanit = await apiIstek(`/api/tamir/${id}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir kaydı alınamadı.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export async function tamirOlustur(dto: TamirOlustur): Promise<Tamir> {
  const yanit = await apiIstek('/api/tamir', {
    method: 'POST',
    body: JSON.stringify({
      cariId: dto.CariId,
      urunId: dto.UrunId,
      subeId: dto.SubeId,
      kabulTarihi: dto.KabulTarihi,
      teslimAlmaAciklamasi: dto.TeslimAlmaAciklamasi ?? '',
      yapilacakIslem: dto.YapilacakIslem ?? '',
      tahminiTeslimTarihi: dto.TahminiTeslimTarihi || null,
      maliyet: dto.Maliyet ?? null,
      musteriFiyati: dto.MusteriFiyati ?? null,
      aciklama: dto.Aciklama ?? '',
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir kaydı oluşturulamadı.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export async function tamirGuncelle(id: number, dto: TamirGuncelle): Promise<Tamir> {
  const yanit = await apiIstek(`/api/tamir/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      kabulTarihi: dto.KabulTarihi,
      teslimAlmaAciklamasi: dto.TeslimAlmaAciklamasi ?? '',
      yapilacakIslem: dto.YapilacakIslem ?? '',
      tahminiTeslimTarihi: dto.TahminiTeslimTarihi || null,
      maliyet: dto.Maliyet ?? null,
      musteriFiyati: dto.MusteriFiyati ?? null,
      aciklama: dto.Aciklama ?? '',
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir kaydı güncellenemedi.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export async function tamirDurumGuncelle(
  id: number,
  dto: TamirDurumGuncelle,
): Promise<Tamir> {
  const yanit = await apiIstek(`/api/tamir/${id}/durum`, {
    method: 'PATCH',
    body: JSON.stringify({ durum: dto.Durum }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir durumu güncellenemedi.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export async function tamirTeslimEt(id: number, dto: TamirTeslim): Promise<Tamir> {
  const yanit = await apiIstek(`/api/tamir/${id}/teslim`, {
    method: 'POST',
    body: JSON.stringify({
      teslimTarihi: dto.TeslimTarihi,
      teslimAciklamasi: dto.TeslimAciklamasi ?? '',
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir teslim edilemedi.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export async function tamirIptalEt(id: number): Promise<Tamir> {
  const yanit = await apiIstek(`/api/tamir/${id}/iptal`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Tamir iptal edilemedi.'))
  const govde = await apiGovdeOku<TamirApi>(yanit)
  return tamirCevir(govde)
}

export function tamirTarihGun(iso: string | null | undefined): string {
  return tarihGun(iso)
}
