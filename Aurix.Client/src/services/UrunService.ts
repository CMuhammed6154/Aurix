import type {
  Ayar,
  Birim,
  Maden,
  Marka,
  TasTanim,
  Urun,
  UrunBarkod,
  UrunBarkodOlustur,
  UrunBilesen,
  UrunBilesenOlustur,
  UrunDetay,
  UrunFiyatGecmisi,
  UrunFiyatGuncelle,
  UrunGrubu,
  UrunGuncelle,
  UrunListe,
  UrunMaliyetFiyat,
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
  kategoriId?: number | null
  kategoriAdi?: string | null
  madenId?: number | null
  madenAdi?: string | null
  ayarId?: number | null
  ayarAdi?: string | null
  gram?: number | null
  anaBarkod?: string | null
  anaUrunId?: number | null
  varyantEtiketi?: string | null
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
  kategoriId?: number | null
  kategoriAdi?: string | null
  markaId?: number | null
  markaAdi?: string | null
  birimId?: number | null
  birimAdi?: string | null
  madenId?: number | null
  madenAdi?: string | null
  ayarId?: number | null
  ayarAdi?: string | null
  model?: string
  koleksiyon?: string
  uretici?: string
  gorselDosyaId?: string | null
  gorselAdi?: string | null
  gorselUrl?: string | null
  anaUrunId?: number | null
  anaUrunNo?: string | null
  anaUrunAdi?: string | null
  varyantEtiketi?: string
  gram?: number | null
  hasGram?: number | null
  brutGram?: number | null
  tasGram?: number | null
  digerBilesenGram?: number | null
  iscilikTuru: string
  iscilikTutari?: number | null
  fireHesapTipi: string
  fireDegeri?: number | null
  fireAsamasi: string
  tasMaliyeti: number
  digerMaliyet: number
  satisFiyatiTipi: string
  satisFiyatiDegeri?: number | null
  guncelSatisFiyati?: number | null
  guncelMaliyet?: number | null
  fiyatGuncellemeTarihi?: string | null
  aciklama: string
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

type BilesenApi = {
  id: number
  urunId: number
  bilesenTuru: string
  aciklama: string
  agirlik?: number | null
  adet: number
  birimId?: number | null
  birimAdi?: string | null
  birimMaliyet?: number | null
  toplamMaliyet?: number | null
  aktifMi: boolean
}

type DetayApi = {
  urun: UrunApi
  barkodlar: BarkodApi[]
  taslar: TasApi[]
  bilesenler: BilesenApi[]
  sertifikalar: SertifikaApi[]
  varyantlar: ListeApi[]
}

function listeCevir(a: ListeApi): UrunListe {
  return {
    Id: a.id,
    UrunNo: a.urunNo,
    UrunAdi: a.urunAdi,
    UrunTipi: a.urunTipi,
    UrunGrubuId: a.urunGrubuId,
    UrunGrubuAdi: a.urunGrubuAdi,
    KategoriId: a.kategoriId,
    KategoriAdi: a.kategoriAdi,
    MadenId: a.madenId,
    MadenAdi: a.madenAdi,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    Gram: a.gram,
    AnaBarkod: a.anaBarkod,
    AnaUrunId: a.anaUrunId,
    VaryantEtiketi: a.varyantEtiketi,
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
    KategoriId: a.kategoriId,
    KategoriAdi: a.kategoriAdi,
    MarkaId: a.markaId,
    MarkaAdi: a.markaAdi,
    BirimId: a.birimId,
    BirimAdi: a.birimAdi,
    MadenId: a.madenId,
    MadenAdi: a.madenAdi,
    AyarId: a.ayarId,
    AyarAdi: a.ayarAdi,
    Model: a.model ?? '',
    Koleksiyon: a.koleksiyon ?? '',
    Uretici: a.uretici ?? '',
    GorselDosyaId: a.gorselDosyaId,
    GorselAdi: a.gorselAdi,
    GorselUrl: a.gorselUrl,
    AnaUrunId: a.anaUrunId,
    AnaUrunNo: a.anaUrunNo,
    AnaUrunAdi: a.anaUrunAdi,
    VaryantEtiketi: a.varyantEtiketi ?? '',
    Gram: a.gram,
    HasGram: a.hasGram,
    IscilikTuru: a.iscilikTuru ?? '',
    IscilikTutari: a.iscilikTutari,
    BrutGram: a.brutGram,
    TasGram: a.tasGram,
    DigerBilesenGram: a.digerBilesenGram,
    FireHesapTipi: a.fireHesapTipi ?? 'Yok',
    FireDegeri: a.fireDegeri,
    FireAsamasi: a.fireAsamasi ?? 'Yok',
    TasMaliyeti: a.tasMaliyeti ?? 0,
    DigerMaliyet: a.digerMaliyet ?? 0,
    SatisFiyatiTipi: a.satisFiyatiTipi ?? 'Sabit',
    SatisFiyatiDegeri: a.satisFiyatiDegeri,
    GuncelSatisFiyati: a.guncelSatisFiyati,
    GuncelMaliyet: a.guncelMaliyet,
    FiyatGuncellemeTarihi: a.fiyatGuncellemeTarihi,
    Aciklama: a.aciklama ?? '',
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

function bilesenCevir(a: BilesenApi): UrunBilesen {
  return {
    Id: a.id,
    UrunId: a.urunId,
    BilesenTuru: a.bilesenTuru,
    Aciklama: a.aciklama ?? '',
    Agirlik: a.agirlik,
    Adet: a.adet,
    BirimId: a.birimId,
    BirimAdi: a.birimAdi,
    BirimMaliyet: a.birimMaliyet,
    ToplamMaliyet: a.toplamMaliyet,
    AktifMi: a.aktifMi,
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
    kategoriId: dto.KategoriId,
    markaId: dto.MarkaId,
    birimId: dto.BirimId,
    madenId: dto.MadenId,
    ayarId: dto.AyarId,
    gram: dto.Gram,
    iscilikTuru: dto.IscilikTuru,
    iscilikTutari: dto.IscilikTutari,
    brutGram: dto.BrutGram,
    digerBilesenGram: dto.DigerBilesenGram ?? 0,
    fireHesapTipi: dto.FireHesapTipi ?? 'Yok',
    fireDegeri: dto.FireDegeri,
    fireAsamasi: dto.FireAsamasi ?? 'Yok',
    tasMaliyeti: dto.TasMaliyeti ?? 0,
    digerMaliyet: dto.DigerMaliyet ?? 0,
    satisFiyatiTipi: dto.SatisFiyatiTipi ?? 'Sabit',
    satisFiyatiDegeri: dto.SatisFiyatiDegeri,
    aciklama: dto.Aciklama,
    model: dto.Model,
    koleksiyon: dto.Koleksiyon,
    uretici: dto.Uretici,
    gorselDosyaId: dto.GorselDosyaId,
    gorselAdi: dto.GorselAdi,
    anaUrunId: dto.AnaUrunId,
    varyantEtiketi: dto.VaryantEtiketi,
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
    bilesenler: dto.Bilesenler?.map((b) => ({
      bilesenTuru: b.BilesenTuru,
      aciklama: b.Aciklama,
      agirlik: b.Agirlik,
      adet: b.Adet,
      birimId: b.BirimId,
      birimMaliyet: b.BirimMaliyet,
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
  kategoriId?: number | null
  madenId?: number | null
  ayarId?: number | null
  barkod?: string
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
    kategoriId: filtre.kategoriId,
    madenId: filtre.madenId,
    ayarId: filtre.ayarId,
    barkod: filtre.barkod,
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
    Bilesenler: (a.bilesenler ?? []).map(bilesenCevir),
    Sertifikalar: (a.sertifikalar ?? []).map(sertifikaCevir),
    Varyantlar: (a.varyantlar ?? []).map(listeCevir),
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

export async function urunFiyatHesapla(id: number): Promise<UrunMaliyetFiyat> {
  const yanit = await apiIstek(`/api/urun/${id}/fiyat-hesapla`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat hesaplanamadı.'))
  }
  const a = await apiGovdeOku<{
    urunId: number
    brutGram?: number | null
    tasGram?: number | null
    digerBilesenGram?: number | null
    gram?: number | null
    milyem?: number | null
    hasGram?: number | null
    hasKuruAlis?: number | null
    hasKuruSatis?: number | null
    altinMaliyeti: number
    iscilikMaliyeti: number
    tasMaliyeti: number
    digerMaliyet: number
    fireMiktariGram: number
    fireMaliyeti: number
    toplamMaliyet: number
    satisFiyatiTipi: string
    satisFiyati: number
    brutKar: number
    karMarjiYuzde: number
    karOraniYuzde: number
  }>(yanit)
  return {
    UrunId: a.urunId,
    BrutGram: a.brutGram,
    TasGram: a.tasGram,
    DigerBilesenGram: a.digerBilesenGram,
    Gram: a.gram,
    Milyem: a.milyem,
    HasGram: a.hasGram,
    HasKuruAlis: a.hasKuruAlis,
    HasKuruSatis: a.hasKuruSatis,
    AltinMaliyeti: a.altinMaliyeti,
    IscilikMaliyeti: a.iscilikMaliyeti,
    TasMaliyeti: a.tasMaliyeti,
    DigerMaliyet: a.digerMaliyet,
    FireMiktariGram: a.fireMiktariGram,
    FireMaliyeti: a.fireMaliyeti,
    ToplamMaliyet: a.toplamMaliyet,
    SatisFiyatiTipi: a.satisFiyatiTipi,
    SatisFiyati: a.satisFiyati,
    BrutKar: a.brutKar,
    KarMarjiYuzde: a.karMarjiYuzde,
    KarOraniYuzde: a.karOraniYuzde,
  }
}

export async function urunFiyatGuncelle(id: number, dto: UrunFiyatGuncelle): Promise<Urun> {
  const yanit = await apiIstek(`/api/urun/${id}/fiyat`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      satisFiyatiTipi: dto.SatisFiyatiTipi,
      satisFiyatiDegeri: dto.SatisFiyatiDegeri,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat güncellenemedi.'))
  }
  return urunCevir(await apiGovdeOku<UrunApi>(yanit))
}

export async function urunFiyatGecmisi(id: number): Promise<UrunFiyatGecmisi[]> {
  const yanit = await apiIstek(`/api/urun/${id}/fiyat-gecmisi`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Fiyat geçmişi alınamadı.'))
  }
  const liste = await apiGovdeOku<
    {
      id: number
      urunId: number
      satisFiyatiTipi: string
      eskiMaliyet?: number | null
      yeniMaliyet?: number | null
      eskiSatisFiyati?: number | null
      yeniSatisFiyati?: number | null
      kaynak: string
      olusturanKullaniciId?: number | null
      olusturmaTarihi: string
    }[]
  >(yanit)
  return (liste ?? []).map((a) => ({
    Id: a.id,
    UrunId: a.urunId,
    SatisFiyatiTipi: a.satisFiyatiTipi,
    EskiMaliyet: a.eskiMaliyet,
    YeniMaliyet: a.yeniMaliyet,
    EskiSatisFiyati: a.eskiSatisFiyati,
    YeniSatisFiyati: a.yeniSatisFiyati,
    Kaynak: a.kaynak,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
  }))
}

export async function urunTopluFiyatGuncelle(): Promise<{
  GuncellenenSayisi: number
  AtlananSayisi: number
  HataliSayisi: number
}> {
  const yanit = await apiIstek('/api/urun/fiyat/toplu-guncelle', { method: 'POST' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Toplu fiyat güncelleme başarısız.'))
  }
  const a = await apiGovdeOku<{
    guncellenenSayisi: number
    atlananSayisi: number
    hataliSayisi: number
  }>(yanit)
  return {
    GuncellenenSayisi: a.guncellenenSayisi,
    AtlananSayisi: a.atlananSayisi,
    HataliSayisi: a.hataliSayisi,
  }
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

export async function urunBilesenleriKaydet(
  urunId: number,
  bilesenler: UrunBilesenOlustur[],
): Promise<UrunBilesen[]> {
  const yanit = await apiIstek(`/api/urun/${urunId}/bilesenler`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(
      bilesenler.map((b) => ({
        bilesenTuru: b.BilesenTuru,
        aciklama: b.Aciklama,
        agirlik: b.Agirlik,
        adet: b.Adet,
        birimId: b.BirimId,
        birimMaliyet: b.BirimMaliyet,
      })),
    ),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Bileşenler kaydedilemedi.'))
  }
  const liste = await apiGovdeOku<BilesenApi[]>(yanit)
  return (liste ?? []).map(bilesenCevir)
}

export async function urunVaryantlariniGetir(anaUrunId: number): Promise<UrunListe[]> {
  const yanit = await apiIstek(`/api/urun/${anaUrunId}/varyantlar`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Varyantlar alınamadı.'))
  }
  const liste = await apiGovdeOku<ListeApi[]>(yanit)
  return (liste ?? []).map(listeCevir)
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

type AyarSunucuYaniti = {
  id: number
  madenId: number
  kod: string
  ad: string
  milyem?: number | null
  aciklama?: string | null
  varsayilanMi: boolean
  aktifMi: boolean
}

function ayarSunucuYanitiEslestir(a: AyarSunucuYaniti): Ayar {
  return {
    Id: a.id,
    MadenId: a.madenId,
    Kod: a.kod,
    Ad: a.ad,
    Milyem: a.milyem,
    Aciklama: a.aciklama,
    VarsayilanMi: a.varsayilanMi,
    AktifMi: a.aktifMi,
  }
}

export function ayarlariGetir(madenId?: number | null, aktifMi = true) {
  const q = new URLSearchParams({ aktifMi: String(aktifMi) })
  if (madenId) q.set('madenId', String(madenId))
  return tanimListeGetir<AyarSunucuYaniti, Ayar>(
    `/api/urun/tanimlar/ayarlar?${q}`,
    ayarSunucuYanitiEslestir,
  )
}

export async function ayarOlustur(istek: {
  MadenId: number
  Kod: string
  Ad: string
  Milyem?: number | null
  Aciklama?: string | null
  VarsayilanMi?: boolean
}): Promise<Ayar> {
  const yanit = await apiIstek('/api/urun/tanimlar/ayarlar', {
    method: 'POST',
    body: JSON.stringify({
      madenId: istek.MadenId,
      kod: istek.Kod,
      ad: istek.Ad,
      milyem: istek.Milyem,
      aciklama: istek.Aciklama ?? '',
      varsayilanMi: istek.VarsayilanMi ?? false,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ayar eklenemedi.'))
  }
  return ayarSunucuYanitiEslestir(await apiGovdeOku<AyarSunucuYaniti>(yanit))
}

export async function ayarGuncelle(
  id: number,
  istek: {
    MadenId: number
    Kod: string
    Ad: string
    Milyem?: number | null
    Aciklama?: string | null
    VarsayilanMi?: boolean
    AktifMi: boolean
  },
): Promise<Ayar> {
  const yanit = await apiIstek(`/api/urun/tanimlar/ayarlar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      madenId: istek.MadenId,
      kod: istek.Kod,
      ad: istek.Ad,
      milyem: istek.Milyem,
      aciklama: istek.Aciklama ?? '',
      varsayilanMi: istek.VarsayilanMi ?? false,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Ayar güncellenemedi.'))
  }
  return ayarSunucuYanitiEslestir(await apiGovdeOku<AyarSunucuYaniti>(yanit))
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
