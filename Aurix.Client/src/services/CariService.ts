import type {
  Cari,
  CariAdres,
  CariAdresOlustur,
  CariBakiye,
  CariDetay,
  CariGuncelle,
  CariHareket,
  CariHareketOlustur,
  CariListe,
  CariOlustur,
  CariYetkili,
  CariYetkiliOlustur,
} from '../models/Cari'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type ListeApi = {
  id: number
  cariNo: string
  cariTipi: string
  musteriMi?: boolean
  tedarikciMi?: boolean
  ticariRolEtiket?: string
  gorunenAd: string
  adSoyad: string
  firmaAdi: string
  unvan: string
  kisaAdi: string
  telefon: string
  email?: string
  vergiNumarasi: string
  cariGrubuId?: number | null
  cariGrubuAdi?: string
  cariGrubu?: string
  entegrasyonDurumu: string
  aktifMi: boolean
  bakiye?: number | null
}

type CariApi = {
  id: number
  firmaId: number
  cariNo: string
  cariTipi: string
  musteriMi?: boolean
  tedarikciMi?: boolean
  ticariRolEtiket?: string
  adSoyad: string
  firmaAdi: string
  unvan: string
  kisaAdi: string
  gorunenAd: string
  vergiDairesi: string
  vergiNumarasi: string
  tcKimlikNo: string
  telefon: string
  telefon2: string
  email: string
  webSitesi: string
  muhasebeKodu: string
  disSistemId: string
  entegrasyonDurumu: string
  cariGrubuId?: number | null
  cariGrubuAdi?: string
  cariGrubu?: string
  ozelKod1: string
  ozelKod2: string
  riskLimiti?: number | null
  vadeGun?: number | null
  fiyatListesiId?: number | null
  fiyatListesiAdi?: string | null
  ozelIndirimOrani?: number | null
  aciklama: string
  aktifMi: boolean
  olusturanKullaniciId: number
  olusturmaTarihi: string
  guncelleyenKullaniciId?: number | null
  guncellemeTarihi?: string | null
  bakiye?: number | null
}

type AdresApi = {
  id: number
  cariId: number
  adresTipi: string
  adres: string
  il: string
  ilce: string
  varsayilanMi: boolean
}

type YetkiliApi = {
  id: number
  cariId: number
  adSoyad: string
  telefon: string
  email: string
  aciklama: string
}

type DetayApi = {
  cari: CariApi
  adresler: AdresApi[]
  yetkililer: YetkiliApi[]
}

type HareketApi = {
  id: number
  firmaId: number
  subeId: number
  cariId: number
  hareketTarihi: string
  hareketTipi: string
  aciklama: string
  borc: number
  alacak: number
  kaynakTipi: string
  kaynakId?: number | null
  olusturanKullaniciId: number
  olusturmaTarihi: string
}

function listeCevir(a: ListeApi): CariListe {
  return {
    Id: a.id,
    CariNo: a.cariNo ?? '',
    CariTipi: a.cariTipi,
    MusteriMi: Boolean(a.musteriMi ?? true),
    TedarikciMi: Boolean(a.tedarikciMi),
    TicariRolEtiket: a.ticariRolEtiket ?? '',
    GorunenAd: a.gorunenAd ?? '',
    AdSoyad: a.adSoyad ?? '',
    FirmaAdi: a.firmaAdi ?? '',
    Unvan: a.unvan ?? '',
    KisaAdi: a.kisaAdi ?? '',
    Telefon: a.telefon ?? '',
    Email: a.email ?? '',
    VergiNumarasi: a.vergiNumarasi ?? '',
    CariGrubuId: a.cariGrubuId ?? null,
    CariGrubuAdi: a.cariGrubuAdi ?? a.cariGrubu ?? '',
    CariGrubu: a.cariGrubuAdi ?? a.cariGrubu ?? '',
    AktifMi: a.aktifMi,
    Bakiye: Number(a.bakiye ?? 0),
  }
}

function cariCevir(a: CariApi): Cari {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    CariNo: a.cariNo ?? '',
    CariTipi: a.cariTipi,
    MusteriMi: Boolean(a.musteriMi ?? true),
    TedarikciMi: Boolean(a.tedarikciMi),
    TicariRolEtiket: a.ticariRolEtiket ?? '',
    AdSoyad: a.adSoyad ?? '',
    FirmaAdi: a.firmaAdi ?? '',
    Unvan: a.unvan ?? '',
    KisaAdi: a.kisaAdi ?? '',
    GorunenAd: a.gorunenAd ?? '',
    VergiDairesi: a.vergiDairesi ?? '',
    VergiNumarasi: a.vergiNumarasi ?? '',
    TcKimlikNo: a.tcKimlikNo ?? '',
    Telefon: a.telefon ?? '',
    Telefon2: a.telefon2 ?? '',
    Email: a.email ?? '',
    WebSitesi: a.webSitesi ?? '',
    CariGrubuId: a.cariGrubuId ?? null,
    CariGrubuAdi: a.cariGrubuAdi ?? a.cariGrubu ?? '',
    CariGrubu: a.cariGrubuAdi ?? a.cariGrubu ?? '',
    OzelKod1: a.ozelKod1 ?? '',
    OzelKod2: a.ozelKod2 ?? '',
    RiskLimiti: a.riskLimiti ?? null,
    VadeGun: a.vadeGun ?? null,
    FiyatListesiId: a.fiyatListesiId ?? null,
    FiyatListesiAdi: a.fiyatListesiAdi ?? null,
    OzelIndirimOrani: a.ozelIndirimOrani ?? null,
    Aciklama: a.aciklama ?? '',
    AktifMi: a.aktifMi,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncelleyenKullaniciId: a.guncelleyenKullaniciId,
    GuncellemeTarihi: a.guncellemeTarihi,
    Bakiye: Number(a.bakiye ?? 0),
  }
}

function adresCevir(a: AdresApi): CariAdres {
  return {
    Id: a.id,
    CariId: a.cariId,
    AdresTipi: a.adresTipi,
    Adres: a.adres ?? '',
    Il: a.il ?? '',
    Ilce: a.ilce ?? '',
    VarsayilanMi: a.varsayilanMi,
  }
}

function yetkiliCevir(a: YetkiliApi): CariYetkili {
  return {
    Id: a.id,
    CariId: a.cariId,
    AdSoyad: a.adSoyad,
    Telefon: a.telefon ?? '',
    Email: a.email ?? '',
    Aciklama: a.aciklama ?? '',
  }
}

function hareketCevir(a: HareketApi): CariHareket {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    SubeId: a.subeId,
    CariId: a.cariId,
    HareketTarihi: a.hareketTarihi,
    HareketTipi: a.hareketTipi,
    Aciklama: a.aciklama ?? '',
    Borc: Number(a.borc ?? 0),
    Alacak: Number(a.alacak ?? 0),
    KaynakTipi: a.kaynakTipi ?? '',
    KaynakId: a.kaynakId,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

function olusturGovde(istek: CariOlustur) {
  return {
    cariTipi: istek.CariTipi,
    musteriMi: istek.MusteriMi,
    tedarikciMi: istek.TedarikciMi,
    adSoyad: istek.AdSoyad ?? '',
    firmaAdi: istek.FirmaAdi ?? '',
    unvan: istek.Unvan ?? '',
    kisaAdi: istek.KisaAdi ?? '',
    vergiDairesi: istek.VergiDairesi ?? '',
    vergiNumarasi: istek.VergiNumarasi ?? '',
    tcKimlikNo: istek.TcKimlikNo ?? '',
    telefon: istek.Telefon ?? '',
    telefon2: istek.Telefon2 ?? '',
    email: istek.Email ?? '',
    webSitesi: istek.WebSitesi ?? '',
    cariGrubuId: istek.CariGrubuId ?? null,
    ozelKod1: istek.OzelKod1 ?? '',
    ozelKod2: istek.OzelKod2 ?? '',
    riskLimiti: istek.RiskLimiti ?? null,
    vadeGun: istek.VadeGun ?? null,
    fiyatListesiId: istek.FiyatListesiId ?? null,
    ozelIndirimOrani: istek.OzelIndirimOrani ?? null,
    aciklama: istek.Aciklama ?? '',
  }
}

export type CariListeSonuc = {
  veriler: CariListe[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  toplamSayfa: number
}

export async function carileriGetir(filtre?: {
  arama?: string
  cariTipi?: string
  aktifMi?: boolean | null
  musteriMi?: boolean | null
  tedarikciMi?: boolean | null
  sayfa?: number
  sayfaBoyutu?: number
}): Promise<CariListeSonuc> {
  const q = sayfalamaQuery({
    sayfa: filtre?.sayfa ?? 1,
    sayfaBoyutu: filtre?.sayfaBoyutu ?? 20,
    arama: filtre?.arama,
    cariTipi: filtre?.cariTipi,
    aktifMi: filtre?.aktifMi === null || filtre?.aktifMi === undefined
      ? undefined
      : filtre.aktifMi,
    musteriMi: filtre?.musteriMi === null || filtre?.musteriMi === undefined
      ? undefined
      : filtre.musteriMi,
    tedarikciMi: filtre?.tedarikciMi === null || filtre?.tedarikciMi === undefined
      ? undefined
      : filtre.tedarikciMi,
  })
  const yanit = await apiIstek(`/api/cari?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cariler alınamadı.'))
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

export async function cariGetir(id: number): Promise<CariDetay> {
  const yanit = await apiIstek(`/api/cari/${id}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari bulunamadı.'))
  }
  const ham = await apiGovdeOku<DetayApi>(yanit)
  return {
    Cari: cariCevir(ham.cari),
    Adresler: (ham.adresler ?? []).map(adresCevir),
    Yetkililer: (ham.yetkililer ?? []).map(yetkiliCevir),
  }
}

export async function cariOlustur(istek: CariOlustur): Promise<Cari> {
  const yanit = await apiIstek('/api/cari', {
    method: 'POST',
    body: JSON.stringify(olusturGovde(istek)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari oluşturulamadı.'))
  }
  return cariCevir(await apiGovdeOku<CariApi>(yanit))
}

export async function cariGuncelle(id: number, istek: CariGuncelle): Promise<Cari> {
  const yanit = await apiIstek(`/api/cari/${id}`, {
    method: 'PUT',
    body: JSON.stringify(olusturGovde(istek)),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari güncellenemedi.'))
  }
  return cariCevir(await apiGovdeOku<CariApi>(yanit))
}

export async function cariPasifYap(id: number): Promise<Cari> {
  const yanit = await apiIstek(`/api/cari/${id}/pasif`, { method: 'PATCH' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari pasif yapılamadı.'))
  }
  return cariCevir(await apiGovdeOku<CariApi>(yanit))
}

export async function cariAktifPasifAyarla(id: number, aktifMi: boolean): Promise<Cari> {
  const yanit = await apiIstek(`/api/cari/${id}/aktif-pasif`, {
    method: 'PATCH',
    body: JSON.stringify({ aktifMi }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari durum güncellenemedi.'))
  }
  return cariCevir(await apiGovdeOku<CariApi>(yanit))
}

export async function cariSil(id: number): Promise<void> {
  const yanit = await apiIstek(`/api/cari/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari silinemedi.'))
  }
}

export async function cariAdresleriGetir(cariId: number): Promise<CariAdres[]> {
  const yanit = await apiIstek(`/api/cari/${cariId}/adresler`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Adresler alınamadı.'))
  }
  const ham = await apiGovdeOku<AdresApi[]>(yanit)
  return (ham ?? []).map(adresCevir)
}

export async function cariAdresEkle(cariId: number, istek: CariAdresOlustur): Promise<CariAdres> {
  const yanit = await apiIstek(`/api/cari/${cariId}/adresler`, {
    method: 'POST',
    body: JSON.stringify({
      adresTipi: istek.AdresTipi,
      adres: istek.Adres ?? '',
      il: istek.Il ?? '',
      ilce: istek.Ilce ?? '',
      varsayilanMi: istek.VarsayilanMi ?? false,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Adres eklenemedi.'))
  }
  return adresCevir(await apiGovdeOku<AdresApi>(yanit))
}

export async function cariAdresGuncelle(
  cariId: number,
  adresId: number,
  istek: CariAdresOlustur,
): Promise<CariAdres> {
  const yanit = await apiIstek(`/api/cari/${cariId}/adresler/${adresId}`, {
    method: 'PUT',
    body: JSON.stringify({
      adresTipi: istek.AdresTipi,
      adres: istek.Adres ?? '',
      il: istek.Il ?? '',
      ilce: istek.Ilce ?? '',
      varsayilanMi: istek.VarsayilanMi ?? false,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Adres güncellenemedi.'))
  }
  return adresCevir(await apiGovdeOku<AdresApi>(yanit))
}

export async function cariAdresSil(cariId: number, adresId: number): Promise<void> {
  const yanit = await apiIstek(`/api/cari/${cariId}/adresler/${adresId}`, {
    method: 'DELETE',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Adres silinemedi.'))
  }
}

export async function cariYetkilileriGetir(cariId: number): Promise<CariYetkili[]> {
  const yanit = await apiIstek(`/api/cari/${cariId}/yetkililer`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yetkililer alınamadı.'))
  }
  const ham = await apiGovdeOku<YetkiliApi[]>(yanit)
  return (ham ?? []).map(yetkiliCevir)
}

export async function cariYetkiliEkle(
  cariId: number,
  istek: CariYetkiliOlustur,
): Promise<CariYetkili> {
  const yanit = await apiIstek(`/api/cari/${cariId}/yetkililer`, {
    method: 'POST',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      telefon: istek.Telefon ?? '',
      email: istek.Email ?? '',
      aciklama: istek.Aciklama ?? '',
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yetkili eklenemedi.'))
  }
  return yetkiliCevir(await apiGovdeOku<YetkiliApi>(yanit))
}

export async function cariYetkiliGuncelle(
  cariId: number,
  yetkiliId: number,
  istek: CariYetkiliOlustur,
): Promise<CariYetkili> {
  const yanit = await apiIstek(`/api/cari/${cariId}/yetkililer/${yetkiliId}`, {
    method: 'PUT',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      telefon: istek.Telefon ?? '',
      email: istek.Email ?? '',
      aciklama: istek.Aciklama ?? '',
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yetkili güncellenemedi.'))
  }
  return yetkiliCevir(await apiGovdeOku<YetkiliApi>(yanit))
}

export async function cariYetkiliSil(cariId: number, yetkiliId: number): Promise<void> {
  const yanit = await apiIstek(`/api/cari/${cariId}/yetkililer/${yetkiliId}`, {
    method: 'DELETE',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Yetkili silinemedi.'))
  }
}

export type CariHareketListeSonuc = {
  veriler: CariHareket[]
  toplamKayit: number
  sayfa: number
  sayfaBoyutu: number
  toplamSayfa: number
  /** Aktif filtreye göre gerçek (sayfa bağımsız) bakiye özeti. */
  bakiye: CariBakiye
}

type BakiyeApi = {
  toplamBorc?: number | null
  toplamAlacak?: number | null
  netBakiye?: number | null
}

function bakiyeCevir(b?: BakiyeApi | null): CariBakiye {
  return {
    ToplamBorc: Number(b?.toplamBorc ?? 0),
    ToplamAlacak: Number(b?.toplamAlacak ?? 0),
    NetBakiye: Number(b?.netBakiye ?? 0),
  }
}

export async function cariHareketleriGetir(
  cariId: number,
  filtre?: {
    baslangicTarihi?: string
    bitisTarihi?: string
    hareketTipi?: string
    sayfa?: number
    sayfaBoyutu?: number
  },
): Promise<CariHareketListeSonuc> {
  const q = sayfalamaQuery({
    sayfa: filtre?.sayfa ?? 1,
    sayfaBoyutu: filtre?.sayfaBoyutu ?? 20,
    baslangicTarihi: filtre?.baslangicTarihi,
    bitisTarihi: filtre?.bitisTarihi,
    hareketTipi: filtre?.hareketTipi,
  })
  const yanit = await apiIstek(`/api/cari/${cariId}/hareketler?${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Hareketler alınamadı.'))
  }
  const ham = await apiGovdeOku<{ bakiye?: BakiyeApi }>(yanit)
  const sayfa = sayfalamaOku<HareketApi>(ham as never)
  return {
    veriler: sayfa.veriler.map(hareketCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    sayfaBoyutu: sayfa.sayfaBoyutu,
    toplamSayfa: sayfa.toplamSayfa,
    bakiye: bakiyeCevir(ham?.bakiye),
  }
}

export async function cariHareketEkle(
  cariId: number,
  istek: CariHareketOlustur,
): Promise<CariHareket> {
  const yanit = await apiIstek(`/api/cari/${cariId}/hareketler`, {
    method: 'POST',
    body: JSON.stringify({
      hareketTarihi: istek.HareketTarihi,
      hareketTipi: istek.HareketTipi,
      borc: istek.Borc,
      alacak: istek.Alacak,
      aciklama: istek.Aciklama ?? '',
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Hareket eklenemedi.'))
  }
  return hareketCevir(await apiGovdeOku<HareketApi>(yanit))
}

type CariGrubuApi = {
  id: number
  firmaId: number
  kod: string
  ad: string
  aktifMi: boolean
  olusturmaTarihi: string
}

function cariGrubuCevir(a: CariGrubuApi): import('../models/Cari').CariGrubu {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    Kod: a.kod ?? '',
    Ad: a.ad ?? '',
    AktifMi: a.aktifMi,
    OlusturmaTarihi: a.olusturmaTarihi,
  }
}

export async function cariGruplariGetir(
  aktifMi: boolean | null = null,
): Promise<import('../models/Cari').CariGrubu[]> {
  const q = aktifMi === null ? '' : `?aktifMi=${aktifMi}`
  const yanit = await apiIstek(`/api/cari/tanimlar/gruplar${q}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari grupları yüklenemedi.'))
  }
  const ham = await apiGovdeOku<CariGrubuApi[]>(yanit)
  return (ham ?? []).map(cariGrubuCevir)
}

export async function cariGrubuOlustur(istek: {
  Ad: string
  Kod?: string
}): Promise<import('../models/Cari').CariGrubu> {
  const yanit = await apiIstek('/api/cari/tanimlar/gruplar', {
    method: 'POST',
    body: JSON.stringify({ ad: istek.Ad, kod: istek.Kod ?? '' }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari grubu eklenemedi.'))
  }
  return cariGrubuCevir(await apiGovdeOku<CariGrubuApi>(yanit))
}

export async function cariGrubuGuncelle(
  id: number,
  istek: { Ad: string; Kod?: string; AktifMi: boolean },
): Promise<import('../models/Cari').CariGrubu> {
  const yanit = await apiIstek(`/api/cari/tanimlar/gruplar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      ad: istek.Ad,
      kod: istek.Kod ?? '',
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari grubu güncellenemedi.'))
  }
  return cariGrubuCevir(await apiGovdeOku<CariGrubuApi>(yanit))
}

export async function cariGrubuPasifeAl(
  id: number,
): Promise<import('../models/Cari').CariGrubu> {
  const yanit = await apiIstek(`/api/cari/tanimlar/gruplar/${id}/pasif`, {
    method: 'POST',
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Cari grubu pasife alınamadı.'))
  }
  return cariGrubuCevir(await apiGovdeOku<CariGrubuApi>(yanit))
}
