import type {
  Cari,
  CariAdres,
  CariAdresOlustur,
  CariDetay,
  CariGuncelle,
  CariHareket,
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
  cariKodu: string
  unvan: string
  cariTipi: string
  telefon: string
  vergiNumarasi: string
  aktifMi: boolean
}

type CariApi = {
  id: number
  firmaId: number
  cariKodu: string
  unvan: string
  cariTipi: string
  vergiDairesi: string
  vergiNumarasi: string
  telefon: string
  email: string
  aciklama: string
  aktifMi: boolean
  olusturanKullaniciId: number
  olusturmaTarihi: string
  guncelleyenKullaniciId?: number | null
  guncellemeTarihi?: string | null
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
    CariKodu: a.cariKodu,
    Unvan: a.unvan,
    CariTipi: a.cariTipi,
    Telefon: a.telefon ?? '',
    VergiNumarasi: a.vergiNumarasi ?? '',
    AktifMi: a.aktifMi,
  }
}

function cariCevir(a: CariApi): Cari {
  return {
    Id: a.id,
    FirmaId: a.firmaId,
    CariKodu: a.cariKodu,
    Unvan: a.unvan,
    CariTipi: a.cariTipi,
    VergiDairesi: a.vergiDairesi ?? '',
    VergiNumarasi: a.vergiNumarasi ?? '',
    Telefon: a.telefon ?? '',
    Email: a.email ?? '',
    Aciklama: a.aciklama ?? '',
    AktifMi: a.aktifMi,
    OlusturanKullaniciId: a.olusturanKullaniciId,
    OlusturmaTarihi: a.olusturmaTarihi,
    GuncelleyenKullaniciId: a.guncelleyenKullaniciId,
    GuncellemeTarihi: a.guncellemeTarihi,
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
    cariKodu: istek.CariKodu,
    unvan: istek.Unvan,
    cariTipi: istek.CariTipi,
    vergiDairesi: istek.VergiDairesi ?? '',
    vergiNumarasi: istek.VergiNumarasi ?? '',
    telefon: istek.Telefon ?? '',
    email: istek.Email ?? '',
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
  const ham = await apiGovdeOku(yanit)
  const sayfa = sayfalamaOku<HareketApi>(ham as never)
  return {
    veriler: sayfa.veriler.map(hareketCevir),
    toplamKayit: sayfa.toplamKayit,
    sayfa: sayfa.sayfa,
    sayfaBoyutu: sayfa.sayfaBoyutu,
    toplamSayfa: sayfa.toplamSayfa,
  }
}
