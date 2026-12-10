import type {
  Alis,
  AlisGuncelle,
  AlisKalem,
  AlisListe,
  AlisOdeme,
  AlisOlustur,
} from '../models/Alis'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  alisNo: string
  alisTarihi: string
  subeId: number
  subeAdi?: string | null
  cariId?: number | null
  cariAdi?: string | null
  genelToplam: number
  paraBirimi: string
  durum: string
  olusturanKullaniciId: number
  alisTuru?: string
  hurdaSahibiAdi?: string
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

type AlisApi = {
  id: number
  firmaId: number
  subeId: number
  subeAdi?: string | null
  alisNo: string
  cariId?: number | null
  cariAdi?: string | null
  alisTarihi: string
  araToplam: number
  indirimTutari: number
  genelToplam: number
  paraBirimi: string
  aciklama: string
  durum: string
  olusturanKullaniciId: number
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
  alisTuru?: string
  hurdaSahibiAdi?: string
  hurdaSahibiKimlikNo?: string
  hurdaSahibiTelefon?: string
  kalemler?: KalemApi[]
  odemeler?: OdemeApi[]
}

function kalemCevir(a: KalemApi): AlisKalem {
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

function odemeCevir(a: OdemeApi): AlisOdeme {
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

function listeCevir(a: ListeApi): AlisListe {
  return {
    Id: a.id,
    AlisNo: a.alisNo,
    AlisTarihi: a.alisTarihi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    GenelToplam: a.genelToplam,
    ParaBirimi: a.paraBirimi,
    Durum: a.durum,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    AlisTuru: a.alisTuru,
    HurdaSahibiAdi: a.hurdaSahibiAdi,
  }
}

function alisCevir(a: AlisApi): Alis {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    AlisNo: a.alisNo,
    CariId: a.cariId,
    CariAdi: a.cariAdi,
    AlisTarihi: a.alisTarihi,
    AraToplam: a.araToplam,
    IndirimTutari: a.indirimTutari,
    GenelToplam: a.genelToplam,
    ParaBirimi: a.paraBirimi,
    Aciklama: a.aciklama ?? '',
    Durum: a.durum,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
    AlisTuru: a.alisTuru,
    HurdaSahibiAdi: a.hurdaSahibiAdi,
    HurdaSahibiKimlikNo: a.hurdaSahibiKimlikNo,
    HurdaSahibiTelefon: a.hurdaSahibiTelefon,
    Kalemler: (a.kalemler ?? []).map(kalemCevir),
    Odemeler: (a.odemeler ?? []).map(odemeCevir),
  }
}

function kalemGovde(k: AlisOlustur['Kalemler'][number]) {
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

function odemeGovde(o: AlisOlustur['Odemeler'][number]) {
  return {
    odemeTipi: o.OdemeTipi || 'Nakit',
    kasaId: o.KasaId,
    tutar: o.Tutar,
    aciklama: o.Aciklama?.trim() || null,
  }
}

export async function alislariGetir(filtre: {
  arama?: string
  alisNo?: string
  cariId?: number
  subeId?: number
  durum?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  sayfa?: number
  sayfaBoyutu?: number
}): Promise<{
  veriler: AlisListe[]
  toplamKayit: number
  sayfa: number
  toplamSayfa: number
}> {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    alisNo: filtre.alisNo,
    cariId: filtre.cariId,
    subeId: filtre.subeId,
    durum: filtre.durum,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
  })
  const yanit = await apiIstek(`/api/alis?${q}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış listesi alınamadı.'))
  const sayfa = sayfalamaOku<ListeApi>(await apiGovdeOku(yanit))
  return {
    veriler: (sayfa.veriler ?? []).map(listeCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    toplamSayfa: sayfa.toplamSayfa,
  }
}

export async function alisGetir(id: number): Promise<Alis> {
  const yanit = await apiIstek(`/api/alis/${id}`)
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış alınamadı.'))
  return alisCevir(await apiGovdeOku<AlisApi>(yanit))
}

export async function alisOlustur(dto: AlisOlustur): Promise<Alis> {
  const yanit = await apiIstek('/api/alis', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      subeId: dto.SubeId,
      cariId: dto.CariId ?? null,
      alisTarihi: dto.AlisTarihi,
      paraBirimi: dto.ParaBirimi,
      indirimTutari: dto.IndirimTutari,
      aciklama: dto.Aciklama?.trim() || null,
      tamamla: dto.Tamamla,
      alisTuru: dto.AlisTuru ?? 'Normal',
      hurdaSahibiAdi: dto.HurdaSahibiAdi?.trim() || null,
      hurdaSahibiKimlikNo: dto.HurdaSahibiKimlikNo?.trim() || null,
      hurdaSahibiTelefon: dto.HurdaSahibiTelefon?.trim() || null,
      kalemler: dto.Kalemler.map(kalemGovde),
      odemeler: dto.Odemeler.map(odemeGovde),
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış oluşturulamadı.'))
  return alisCevir(await apiGovdeOku<AlisApi>(yanit))
}

export async function alisGuncelle(id: number, dto: AlisGuncelle): Promise<Alis> {
  const yanit = await apiIstek(`/api/alis/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      cariId: dto.CariId ?? null,
      alisTarihi: dto.AlisTarihi,
      indirimTutari: dto.IndirimTutari,
      aciklama: dto.Aciklama?.trim() || null,
      kalemler: dto.Kalemler.map(kalemGovde),
      odemeler: dto.Odemeler.map(odemeGovde),
    }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış güncellenemedi.'))
  return alisCevir(await apiGovdeOku<AlisApi>(yanit))
}

export async function alisTamamla(id: number): Promise<Alis> {
  const yanit = await apiIstek(`/api/alis/${id}/tamamla`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış tamamlanamadı.'))
  return alisCevir(await apiGovdeOku<AlisApi>(yanit))
}

export async function alisIptalEt(id: number): Promise<Alis> {
  const yanit = await apiIstek(`/api/alis/${id}/iptal`, { method: 'POST' })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Alış iptal edilemedi.'))
  return alisCevir(await apiGovdeOku<AlisApi>(yanit))
}

export function alisTarihGun(iso: string | null | undefined): string {
  if (!iso) return ''
  return iso.slice(0, 10)
}
