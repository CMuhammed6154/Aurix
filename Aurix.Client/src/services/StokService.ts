import type {
  Stok,
  StokHareket,
  StokHareketListe,
  StokHareketManuel,
  StokListe,
  StokTransfer,
} from '../models/Stok'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery, type SayfalamaYanit } from './sayfalama'

type ListeApi = {
  id: number
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  subeId: number
  subeAdi?: string | null
  miktar: number
  gram?: number | null
  hasGram?: number | null
  birimMaliyet: number
  kritikStokMiktari?: number | null
}

type StokApi = {
  id: number
  firmaId: number
  subeId: number
  subeAdi?: string | null
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  urunAktifMi: boolean
  miktar: number
  gram?: number | null
  hasGram?: number | null
  birimMaliyet: number
  aktifMi: boolean
  olusturmaTarihi: string
  guncellemeTarihi?: string | null
}

type HareketListeApi = {
  id: number
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  subeId: number
  subeAdi?: string | null
  hareketTipi: string
  miktar: number
  gram?: number | null
  hasGram?: number | null
  ayarId?: number | null
  ayarAdi?: string | null
  oncekiStok?: number | null
  sonrakiStok?: number | null
  ilgiliHareketId?: number | null
  hareketTarihi: string
  kaynakTipi: string
  kaynakId?: number | null
  aciklama: string
  olusturanKullaniciId: number
  birimMaliyet?: number | null
  toplamMaliyet?: number | null
  hasMaliyeti?: number | null
  iscilikMaliyeti?: number | null
  tasMaliyeti?: number | null
  digerMaliyet?: number | null
  kurDegeri?: number | null
}

type HareketApi = {
  id: number
  firmaId: number
  subeId: number
  subeAdi?: string | null
  urunId: number
  urunNo?: string | null
  urunAdi?: string | null
  hareketTipi: string
  miktar: number
  gram?: number | null
  hasGram?: number | null
  ayarId?: number | null
  ayarAdi?: string | null
  oncekiStok?: number | null
  sonrakiStok?: number | null
  ilgiliHareketId?: number | null
  hareketTarihi: string
  aciklama: string
  kaynakTipi: string
  kaynakId?: number | null
  olusturanKullaniciId: number
  olusturmaTarihi: string
  birimMaliyet?: number | null
  toplamMaliyet?: number | null
  hasMaliyeti?: number | null
  iscilikMaliyeti?: number | null
  tasMaliyeti?: number | null
  digerMaliyet?: number | null
  kurDegeri?: number | null
}

function listeCevir(a: ListeApi): StokListe {
  return {
    Id: a.id,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    Miktar: a.miktar,
    Gram: a.gram,
    HasGram: a.hasGram,
    BirimMaliyet: a.birimMaliyet,
    KritikStokMiktari: a.kritikStokMiktari ?? null,
  }
}

function stokCevir(a: StokApi): Stok {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    UrunAktifMi: a.urunAktifMi,
    Miktar: a.miktar,
    Gram: a.gram,
    HasGram: a.hasGram,
    BirimMaliyet: a.birimMaliyet,
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncellemeTarihi: a.guncellemeTarihi,
  }
}

function hareketListeCevir(a: HareketListeApi): StokHareketListe {
  return {
    Id: a.id,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    HareketTipi: a.hareketTipi,
    Miktar: a.miktar,
    Gram: a.gram,
    HasGram: a.hasGram,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    OncekiStok: a.oncekiStok,
    SonrakiStok: a.sonrakiStok,
    IlgiliHareketId: a.ilgiliHareketId,
    HareketTarihi: a.hareketTarihi,
    KaynakTipi: a.kaynakTipi,
    KaynakId: a.kaynakId,
    Aciklama: a.aciklama ?? '',
    OlusturanKullaniciId: a.olusturanKullaniciId,
    BirimMaliyet: a.birimMaliyet,
    ToplamMaliyet: a.toplamMaliyet,
    HasMaliyeti: a.hasMaliyeti,
    IscilikMaliyeti: a.iscilikMaliyeti,
    TasMaliyeti: a.tasMaliyeti,
    DigerMaliyet: a.digerMaliyet,
    KurDegeri: a.kurDegeri,
  }
}

function hareketCevir(a: HareketApi): StokHareket {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    SubeAdi: a.subeAdi,
    UrunId: a.urunId,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    HareketTipi: a.hareketTipi,
    Miktar: a.miktar,
    Gram: a.gram,
    HasGram: a.hasGram,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    OncekiStok: a.oncekiStok,
    SonrakiStok: a.sonrakiStok,
    IlgiliHareketId: a.ilgiliHareketId,
    HareketTarihi: a.hareketTarihi,
    Aciklama: a.aciklama ?? '',
    KaynakTipi: a.kaynakTipi,
    KaynakId: a.kaynakId,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    BirimMaliyet: a.birimMaliyet,
    ToplamMaliyet: a.toplamMaliyet,
    HasMaliyeti: a.hasMaliyeti,
    IscilikMaliyeti: a.iscilikMaliyeti,
    TasMaliyeti: a.tasMaliyeti,
    DigerMaliyet: a.digerMaliyet,
    KurDegeri: a.kurDegeri,
  }
}

export async function stoklariGetir(filtre: {
  arama?: string
  subeId?: number | null
  urunId?: number | null
  sayfa?: number
  sayfaBoyutu?: number
}) {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    arama: filtre.arama,
    subeId: filtre.subeId,
    urunId: filtre.urunId,
  })
  const yanit = await apiIstek(`/api/stok?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok listesi alınamadı.'))
  }
  const govde = await apiGovdeOku<SayfalamaYanit<ListeApi> | ListeApi[]>(yanit)
  const sayfa = sayfalamaOku<ListeApi>(govde)
  return {
    ...sayfa,
    veriler: sayfa.veriler.map(listeCevir),
  }
}

export async function stokBakiyeGetir(subeId: number, urunId: number): Promise<Stok> {
  const q = new URLSearchParams({
    subeId: String(subeId),
    urunId: String(urunId),
  })
  const yanit = await apiIstek(`/api/stok/bakiye?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok bakiyesi alınamadı.'))
  }
  return stokCevir(await apiGovdeOku<StokApi>(yanit))
}

export async function stokHareketleriGetir(filtre: {
  urunId?: number | null
  subeId?: number | null
  hareketTipi?: string
  kaynakTipi?: string
  baslangicTarihi?: string
  bitisTarihi?: string
  sayfa?: number
  sayfaBoyutu?: number
}) {
  const q = sayfalamaQuery({
    sayfa: filtre.sayfa,
    sayfaBoyutu: filtre.sayfaBoyutu,
    urunId: filtre.urunId,
    subeId: filtre.subeId,
    hareketTipi: filtre.hareketTipi,
    kaynakTipi: filtre.kaynakTipi,
    baslangicTarihi: filtre.baslangicTarihi,
    bitisTarihi: filtre.bitisTarihi,
  })
  const yanit = await apiIstek(`/api/stok/hareketler?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok hareketleri alınamadı.'))
  }
  const govde = await apiGovdeOku<SayfalamaYanit<HareketListeApi> | HareketListeApi[]>(yanit)
  const sayfa = sayfalamaOku<HareketListeApi>(govde)
  return {
    ...sayfa,
    veriler: sayfa.veriler.map(hareketListeCevir),
  }
}

function manuelGovde(dto: StokHareketManuel) {
  return {
    urunId: dto.UrunId,
    subeId: dto.SubeId,
    miktar: dto.Miktar,
    gram: dto.Gram ?? null,
    hasGram: dto.HasGram ?? null,
    hareketTarihi: dto.HareketTarihi,
    aciklama: dto.Aciklama?.trim() || null,
    birimMaliyet: dto.BirimMaliyet ?? null,
  }
}

export async function stokGirisYap(dto: StokHareketManuel): Promise<StokHareket> {
  const yanit = await apiIstek('/api/stok/giris', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(manuelGovde(dto)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok girişi kaydedilemedi.'))
  }
  return hareketCevir(await apiGovdeOku<HareketApi>(yanit))
}

export async function stokCikisYap(dto: StokHareketManuel): Promise<StokHareket> {
  const yanit = await apiIstek('/api/stok/cikis', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(manuelGovde(dto)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok çıkışı kaydedilemedi.'))
  }
  return hareketCevir(await apiGovdeOku<HareketApi>(yanit))
}

export async function stokTransferYap(dto: StokTransfer): Promise<{
  CikisHareket: StokHareket
  GirisHareket: StokHareket
}> {
  const yanit = await apiIstek('/api/stok/transfer', {
    method: 'POST',
    body: JSON.stringify({
      urunId: dto.UrunId,
      kaynakSubeId: dto.KaynakSubeId,
      hedefSubeId: dto.HedefSubeId,
      miktar: dto.Miktar,
      gram: dto.Gram ?? null,
      hasGram: dto.HasGram ?? null,
      hareketTarihi: dto.HareketTarihi,
      aciklama: dto.Aciklama?.trim() || null,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Stok transferi kaydedilemedi.'))
  }
  const govde = await apiGovdeOku<{
    cikisHareket: HareketApi
    girisHareket: HareketApi
  }>(yanit)
  return {
    CikisHareket: hareketCevir(govde.cikisHareket),
    GirisHareket: hareketCevir(govde.girisHareket),
  }
}

/** Ürünün kritik stok eşiğini ayarlar; null eşiği kaldırır. */
export async function kritikEsikAyarla(urunId: number, kritikStokMiktari: number | null): Promise<void> {
  const yanit = await apiIstek(`/api/stok/urun/${urunId}/kritik-esik`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ kritikStokMiktari }),
  })
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, 'Kritik stok eşiği kaydedilemedi.'))
}
