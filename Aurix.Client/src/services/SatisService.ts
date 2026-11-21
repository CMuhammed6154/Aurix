import type {
  Satis,
  SatisGuncelle,
  SatisKalem,
  SatisListe,
  SatisOdeme,
  SatisOlustur,
} from '../models/Satis'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  satisNo: string
  satisTarihi: string
  subeId: number
  subeAdi?: string | null
  cariId?: number | null
  cariAdi?: string | null
  genelToplam: number
  paraBirimi: string
  durum: string
  olusturanKullaniciId: number
}

type KalemApi = {
  id: number
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  miktar: number
  gram?: number | null
  hasGram?: number | null
  birimFiyat: number
  indirimTutari: number
  kdvOrani?: number | null
  iscilikTutari: number
  tasMaliyeti: number
  digerMaliyet: number
  satirToplami: number
  siraNo: number
  maliyet?: number | null
  brutKar?: number | null
  ayarId?: number | null
  ayarAdi?: string | null
  milyem?: number | null
  brutGram?: number | null
  tasGram?: number | null
  fireMiktari?: number | null
  altinKuru?: number | null
  dovizKuru?: number | null
}

type OdemeApi = {
  id: number
  odemeTipi: string
  kasaId: number
  kasaAdi?: string | null
  tutar: number
  paraBirimi: string
  kasaParaBirimi: string
  kasaTutari: number
  kurDegeri?: number | null
  aciklama: string
}

type SatisApi = {
  id: number
  firmaId: number
  subeId: number
  subeAdi?: string | null
  satisNo: string
  cariId?: number | null
  cariAdi?: string | null
  satisTarihi: string
  araToplam: number
  indirimTutari: number
  genelToplam: number
  paraBirimi: string
  aciklama: string
  durum: string
  olusturanKullaniciId: number
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
  kalemler?: KalemApi[]
  odemeler?: OdemeApi[]
}

function kalemCevir(a: KalemApi): SatisKalem {
  return {
    Id: a.id,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    Miktar: a.miktar,
    Gram: a.gram,
    HasGram: a.hasGram,
    BirimFiyat: a.birimFiyat,
    IndirimTutari: a.indirimTutari,
    KdvOrani: a.kdvOrani,
    IscilikTutari: a.iscilikTutari,
    TasMaliyeti: a.tasMaliyeti,
    DigerMaliyet: a.digerMaliyet,
    SatirToplami: a.satirToplami,
    SiraNo: a.siraNo,
    Maliyet: a.maliyet,
    BrutKar: a.brutKar,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    Milyem: a.milyem,
    BrutGram: a.brutGram,
    TasGram: a.tasGram,
    FireMiktari: a.fireMiktari,
    AltinKuru: a.altinKuru,
    DovizKuru: a.dovizKuru,
  }
}

function odemeCevir(a: OdemeApi): SatisOdeme {
  return {
    Id: a.id,
    OdemeTipi: a.odemeTipi,
    KasaId: a.kasaId,
    KasaAdi: a.kasaAdi,
    Tutar: a.tutar,
    ParaBirimi: a.paraBirimi,
    KasaParaBirimi: a.kasaParaBirimi,
    KasaTutari: a.kasaTutari,
    KurDegeri: a.kurDegeri,
    Aciklama: a.aciklama ?? '',
  }
}

function listeCevir(a: ListeApi): SatisListe {
  return {
    Id: a.id,
    SatisNo: a.satisNo,
    SatisTarihi: a.satisTarihi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    GenelToplam: a.genelToplam,
    ParaBirimi: a.paraBirimi,
    Durum: a.durum,
    OlusturanKullaniciId: a.olusturanKullaniciId,
  }
}

function satisCevir(a: SatisApi): Satis {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    SatisNo: a.satisNo,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    SatisTarihi: a.satisTarihi,
    AraToplam: a.araToplam,
    IndirimTutari: a.indirimTutari,
    GenelToplam: a.genelToplam,
    ParaBirimi: a.paraBirimi,
    Aciklama: a.aciklama ?? '',
    Durum: a.durum,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
    Kalemler: (a.kalemler ?? []).map(kalemCevir),
    Odemeler: (a.odemeler ?? []).map(odemeCevir),
  }
}

function kalemGovde(k: SatisOlustur['Kalemler'][number]) {
  return {
    urunId: k.UrunId,
    miktar: k.Miktar,
    gram: k.Gram ?? null,
    hasGram: k.HasGram ?? null,
    birimFiyat: k.BirimFiyat,
    indirimTutari: k.IndirimTutari,
    kdvOrani: k.KdvOrani ?? null,
    iscilikTutari: k.IscilikTutari ?? null,
    tasMaliyeti: k.TasMaliyeti ?? 0,
    digerMaliyet: k.DigerMaliyet ?? 0,
  }
}

function odemeGovde(o: SatisOlustur['Odemeler'][number]) {
  return {
    odemeTipi: o.OdemeTipi || 'Nakit',
    kasaId: o.KasaId,
    tutar: o.Tutar,
    aciklama: o.Aciklama?.trim() || null,
  }
}

export async function satislariGetir(filtre: {
  arama?: string
  satisNo?: string
  cariId?: number
  subeId?: number
  durum?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  sayfa?: number
  sayfaBoyutu?: number
}): Promise<{
  veriler: SatisListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
}> {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    satisNo: filtre.satisNo,
    cariId: filtre.cariId,
    subeId: filtre.subeId,
    durum: filtre.durum,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
  })
  const yanit = await apiIstek(`/api/satis?${q}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış listesi alınamadı.'))
  const sayfa = sayfalamaOku<ListeApi>(await apiGovdeOku(yanit))
  return {
    veriler: (sayfa.veriler ?? []).map(listeCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    toplamSayfa: sayfa.toplamSayfa,
  }
}

export async function satisGetir(id: number): Promise<Satis> {
  const yanit = await apiIstek(`/api/satis/${id}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış alınamadı.'))
  return satisCevir(await apiGovdeOku<SatisApi>(yanit))
}

export async function satisOlustur(dto: SatisOlustur): Promise<Satis> {
  const yanit = await apiIstek('/api/satis', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      subeId: dto.SubeId,
      cariId: dto.CariId ?? null,
      satisTarihi: dto.SatisTarihi,
      paraBirimi: dto.ParaBirimi,
      indirimTutari: dto.IndirimTutari,
      aciklama: dto.Aciklama?.trim() || null,
      tamamla: dto.Tamamla,
      kalemler: dto.Kalemler.map(kalemGovde),
      odemeler: dto.Odemeler.map(odemeGovde),
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış oluşturulamadı.'))
  return satisCevir(await apiGovdeOku<SatisApi>(yanit))
}

export async function satisGuncelle(id: number, dto: SatisGuncelle): Promise<Satis> {
  const yanit = await apiIstek(`/api/satis/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      cariId: dto.CariId ?? null,
      satisTarihi: dto.SatisTarihi,
      indirimTutari: dto.IndirimTutari,
      aciklama: dto.Aciklama?.trim() || null,
      kalemler: dto.Kalemler.map(kalemGovde),
      odemeler: dto.Odemeler.map(odemeGovde),
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış güncellenemedi.'))
  return satisCevir(await apiGovdeOku<SatisApi>(yanit))
}

export async function satisTamamla(id: number): Promise<Satis> {
  const yanit = await apiIstek(`/api/satis/${id}/tamamla`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış tamamlanamadı.'))
  return satisCevir(await apiGovdeOku<SatisApi>(yanit))
}

export async function satisIptalEt(id: number): Promise<Satis> {
  const yanit = await apiIstek(`/api/satis/${id}/iptal`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Satış iptal edilemedi.'))
  return satisCevir(await apiGovdeOku<SatisApi>(yanit))
}

export function satisTarihGun(iso: string | null | undefined): string {
  if (!iso) return ''
  return iso.slice(0, 10)
}
