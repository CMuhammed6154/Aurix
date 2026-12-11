import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

type Sayfa<T> = { Veriler: T[]; ToplamKayit: number; Sayfa: number; ToplamSayfa: number }

function donustur(deger: unknown, buyuk: boolean): unknown {
  if (Array.isArray(deger)) return deger.map((d) => donustur(d, buyuk))
  if (deger && typeof deger === 'object') {
    const sonuc: Record<string, unknown> = {}
    for (const [k, v] of Object.entries(deger as Record<string, unknown>)) {
      sonuc[(buyuk ? k.charAt(0).toUpperCase() : k.charAt(0).toLowerCase()) + k.slice(1)] = donustur(v, buyuk)
    }
    return sonuc
  }
  return deger
}

async function oku<T>(yanit: Response, hata: string): Promise<T> {
  if (!yanit.ok) throw new Error(await apiHataOku(yanit, hata))
  return donustur(await apiGovdeOku(yanit), true) as T
}

const govde = (d: unknown) => JSON.stringify(donustur(d, false))

function sorgu(f: Record<string, unknown>) {
  const q = new URLSearchParams()
  for (const [k, v] of Object.entries(f)) if (v !== undefined && v !== null && v !== '') q.set(k, String(v))
  return q.toString()
}

// ---------------- Döviz Alış-Satış ----------------
export type DovizCevrim = {
  Id: number
  SubeId: number
  CevrimNo: string
  Tarih: string
  Yon: string
  DovizParaBirimi: string
  DovizTutar: number
  Kur: number
  TlTutar: number
  DovizKasaId: number
  TlKasaId: number
  Durum: string
  Aciklama: string
}

export const dovizCevrimListele = async (f: { yon?: string; durum?: string; baslangic?: string; bitis?: string }) =>
  oku<Sayfa<DovizCevrim>>(await apiIstek(`/api/doviz-cevrim?${sorgu({ ...f, sayfaBoyutu: 100 })}`), 'Döviz işlemleri alınamadı.')

export const dovizCevrimOlustur = async (dto: {
  Tarih: string | null
  Yon: string
  DovizTutar: number
  Kur: number
  DovizKasaId: number
  TlKasaId: number
  Aciklama: string
}) => oku<DovizCevrim>(await apiIstek('/api/doviz-cevrim', { method: 'POST', body: govde(dto) }), 'Döviz işlemi kaydedilemedi.')

export const dovizCevrimIptal = async (id: number) =>
  oku<DovizCevrim>(await apiIstek(`/api/doviz-cevrim/${id}/iptal`, { method: 'POST' }), 'Döviz işlemi iptal edilemedi.')

// ---------------- Karma tahsilat / ödeme ----------------
export type KarmaIslemSatir = { Id: number; KasaId: number; KasaAdi: string | null; ParaBirimi: string; Tutar: number }
export type KarmaIslem = {
  Id: number
  SubeId: number
  IslemNo: string
  Tarih: string
  CariId: number
  CariAdi: string | null
  Yon: string
  Durum: string
  Aciklama: string
  Satirlar: KarmaIslemSatir[]
}

export const karmaIslemListele = async (f: { yon?: string; durum?: string; baslangic?: string; bitis?: string }) =>
  oku<Sayfa<KarmaIslem>>(await apiIstek(`/api/karma-islem?${sorgu({ ...f, sayfaBoyutu: 100 })}`), 'Karma işlemler alınamadı.')

export const karmaIslemOlustur = async (dto: {
  Tarih: string | null
  CariId: number
  Yon: string
  Aciklama: string
  Satirlar: { KasaId: number; Tutar: number }[]
}) => oku<KarmaIslem>(await apiIstek('/api/karma-islem', { method: 'POST', body: govde(dto) }), 'Karma işlem kaydedilemedi.')

export const karmaIslemIptal = async (id: number) =>
  oku<KarmaIslem>(await apiIstek(`/api/karma-islem/${id}/iptal`, { method: 'POST' }), 'Karma işlem iptal edilemedi.')

// ---------------- Havale istekleri ----------------
export type HavaleIstegi = {
  Id: number
  SubeId: number
  IstekNo: string
  Yon: string
  BankaHesapId: number
  HesapAdi: string | null
  ParaBirimi: string | null
  CariId: number | null
  CariAdi: string | null
  Tutar: number
  GonderenAlici: string
  Durum: string
  Aciklama: string
  OlusturmaTarihi: string
  SonuclanmaTarihi: string | null
}

export const havaleIstegiListele = async (f: { yon?: string; durum?: string; arama?: string }) =>
  oku<Sayfa<HavaleIstegi>>(await apiIstek(`/api/havale-istegi?${sorgu({ ...f, sayfaBoyutu: 100 })}`), 'Havale istekleri alınamadı.')

export const havaleIstegiOlustur = async (dto: {
  Yon: string
  BankaHesapId: number
  CariId: number | null
  Tutar: number
  GonderenAlici: string
  Aciklama: string
}) => oku<HavaleIstegi>(await apiIstek('/api/havale-istegi', { method: 'POST', body: govde(dto) }), 'Havale isteği kaydedilemedi.')

export const havaleIstegiOnayla = async (id: number) =>
  oku<HavaleIstegi>(await apiIstek(`/api/havale-istegi/${id}/onayla`, { method: 'POST' }), 'Havale isteği onaylanamadı.')

export const havaleIstegiReddet = async (id: number) =>
  oku<HavaleIstegi>(await apiIstek(`/api/havale-istegi/${id}/reddet`, { method: 'POST' }), 'Havale isteği reddedilemedi.')

// ---------------- Gün sonu ----------------
export type GunSonuKasa = {
  KasaId: number
  KasaAdi: string
  ParaBirimi: string
  AcilisBakiye: number
  Giris: number
  Cikis: number
  SistemBakiye: number
  SayilanTutar: number | null
  Fark: number | null
}
export type GunSonu = {
  Id: number
  SubeId: number
  Tarih: string
  Durum: string
  Aciklama: string
  KapanisTarihi: string
  Kasalar: GunSonuKasa[]
}

export const gunSonuOnizleme = async (tarih: string) =>
  oku<GunSonuKasa[]>(await apiIstek(`/api/gun-sonu/onizleme?${sorgu({ tarih })}`), 'Gün sonu özeti alınamadı.')

export const gunSonuListele = async () => oku<GunSonu[]>(await apiIstek('/api/gun-sonu?limit=60'), 'Gün sonları alınamadı.')

export const gunSonuGetir = async (id: number) => oku<GunSonu>(await apiIstek(`/api/gun-sonu/${id}`), 'Gün sonu alınamadı.')

export const gunSonuKapat = async (dto: { Tarih: string; Aciklama: string; Satirlar: { KasaId: number; SayilanTutar: number }[] }) =>
  oku<GunSonu>(await apiIstek('/api/gun-sonu', { method: 'POST', body: govde(dto) }), 'Gün sonu kaydedilemedi.')

// ---------------- Personel hedef / prim ----------------
export type PersonelHedef = {
  KullaniciId: number
  AdSoyad: string
  HedefTutar: number | null
  PrimOrani: number | null
  GerceklesenTutar: number
  SatisAdedi: number
  PrimTutari: number
  HedefYuzdesi: number | null
}

export const personelHedefListele = async (donem: string) =>
  oku<PersonelHedef[]>(await apiIstek(`/api/personel-hedef?${sorgu({ donem })}`), 'Personel hedefleri alınamadı.')

export const personelHedefKaydet = async (dto: { KullaniciId: number; Donem: string; HedefTutar: number; PrimOrani: number }) =>
  oku<PersonelHedef[]>(await apiIstek('/api/personel-hedef', { method: 'PUT', body: govde(dto) }), 'Hedef kaydedilemedi.')

// ---------------- KVKK ----------------
export type KvkkOnay = {
  Id: number
  CariId: number
  CariAdi: string | null
  Tur: string
  Durum: string
  Kanal: string
  OnayTarihi: string
  GeriAlmaTarihi: string | null
  Aciklama: string
}
export type KvkkCariOzet = { CariId: number; CariAdi: string; AydinlatmaMetniVar: boolean; AcikRizaVar: boolean; TicariIletiVar: boolean }

export const KVKK_TUR_ETIKET: Record<string, string> = {
  AydinlatmaMetni: 'Aydınlatma metni',
  AcikRiza: 'Açık rıza',
  TicariIleti: 'Ticari elektronik ileti',
}
export const KVKK_KANAL_ETIKET: Record<string, string> = { Yazili: 'Yazılı', Sozlu: 'Sözlü', Elektronik: 'Elektronik' }

export const kvkkListele = async (f: { cariId?: number | null; tur?: string; durum?: string }) =>
  oku<Sayfa<KvkkOnay>>(await apiIstek(`/api/kvkk?${sorgu({ ...f, sayfaBoyutu: 100 })}`), 'KVKK kayıtları alınamadı.')

export const kvkkCariOzet = async (arama: string) =>
  oku<KvkkCariOzet[]>(await apiIstek(`/api/kvkk/cari-ozet?${sorgu({ arama })}`), 'KVKK özeti alınamadı.')

export const kvkkOlustur = async (dto: { CariId: number; Tur: string; Kanal: string; OnayTarihi: string | null; Aciklama: string }) =>
  oku<KvkkOnay>(await apiIstek('/api/kvkk', { method: 'POST', body: govde(dto) }), 'KVKK onayı kaydedilemedi.')

export const kvkkGeriAl = async (id: number) =>
  oku<KvkkOnay>(await apiIstek(`/api/kvkk/${id}/geri-al`, { method: 'POST' }), 'KVKK onayı geri alınamadı.')