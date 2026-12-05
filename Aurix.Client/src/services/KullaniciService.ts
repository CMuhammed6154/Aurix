import type {
  FirmaKullanici,
  FirmaKullaniciGuncelle,
  FirmaKullaniciOlustur,
  FirmaOturumSube,
} from '../models/FirmaAyarlar'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type KullaniciApi = {
  id: number
  adSoyad: string
  email: string
  aktifMi: boolean
  olusturmaTarihi: string
  roller: string[]
  rolIdleri: number[]
  subeler: { subeId: number; subeAdi: string }[]
}

function cevir(k: KullaniciApi): FirmaKullanici {
  return {
    Id: k.id,
    AdSoyad: k.adSoyad,
    Email: k.email,
    AktifMi: k.aktifMi,
    OlusturmaTarihi: k.olusturmaTarihi,
    Roller: k.roller ?? [],
    RolIdleri: k.rolIdleri ?? [],
    Subeler: (k.subeler ?? []).map((s) => ({ SubeId: s.subeId, SubeAdi: s.subeAdi })),
  }
}

export async function kullanicilariGetir(): Promise<FirmaKullanici[]> {
  const yanit = await apiIstek(`/api/kullanici?${sayfalamaQuery({ sayfa: 1, sayfaBoyutu: 100 })}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcılar alınamadı.'))
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<KullaniciApi>(ham as never).veriler.map(cevir)
}

export async function kullaniciOlustur(istek: FirmaKullaniciOlustur): Promise<FirmaKullanici> {
  const yanit = await apiIstek('/api/kullanici', {
    method: 'POST',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      email: istek.Email,
      sifre: istek.Sifre,
      rolIdleri: istek.RolIdleri,
      subeIdleri: istek.SubeIdleri,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcı oluşturulamadı.'))
  }
  return cevir((await apiGovdeOku<KullaniciApi>(yanit)))
}

export async function kullaniciGuncelle(
  id: number,
  istek: FirmaKullaniciGuncelle,
): Promise<FirmaKullanici> {
  const yanit = await apiIstek(`/api/kullanici/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      adSoyad: istek.AdSoyad,
      email: istek.Email,
      rolIdleri: istek.RolIdleri,
      subeIdleri: istek.SubeIdleri,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcı güncellenemedi.'))
  }
  return cevir((await apiGovdeOku<KullaniciApi>(yanit)))
}

export async function kullaniciSifreDegistir(id: number, yeniSifre: string): Promise<void> {
  const yanit = await apiIstek(`/api/kullanici/${id}/sifre`, {
    method: 'PUT',
    body: JSON.stringify({ yeniSifre }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Şifre değiştirilemedi.'))
  }
}

/** Oturumdaki kullanıcının kendi parolasını değiştirir (mevcut parola doğrulanır). */
export async function kendiSifremiDegistir(mevcutSifre: string, yeniSifre: string): Promise<void> {
  const yanit = await apiIstek('/api/auth/sifre', {
    method: 'PUT',
    body: JSON.stringify({ mevcutSifre, yeniSifre }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Parola değiştirilemedi.'))
  }
}

export async function kullaniciPasifYap(id: number): Promise<FirmaKullanici> {
  const yanit = await apiIstek(`/api/kullanici/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcı pasif yapılamadı.'))
  }
  return cevir((await apiGovdeOku<KullaniciApi>(yanit)))
}

export async function firmaSubeleriniGetir(): Promise<FirmaOturumSube[]> {
  const yanit = await apiIstek('/api/firma-oturum/subeler')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Şubeler alınamadı.'))
  }
  return subeleriCevir((await apiGovdeOku<SubeApi[]>(yanit)))
}

/** Ayarlar ekranı: tüm şubeler (aktif + pasif). Yeni şube oluşturulamaz. */
export async function firmaTumSubeleriGetir(): Promise<FirmaOturumSube[]> {
  const yanit = await apiIstek('/api/firma-oturum/subeler/tum')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Şubeler alınamadı.'))
  }
  return subeleriCevir((await apiGovdeOku<SubeApi[]>(yanit)))
}

export async function firmaSubeIletisimGuncelle(
  id: number,
  istek: import('../models/FirmaAyarlar').FirmaSubeGuncelleIstek,
): Promise<void> {
  const yanit = await apiIstek(`/api/firma-oturum/subeler/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      yetkiliKisi: istek.YetkiliKisi ?? '',
      telefon: istek.Telefon ?? '',
      email: istek.Email ?? '',
      adres: istek.Adres ?? '',
      il: istek.Il ?? '',
      ilce: istek.Ilce ?? '',
      postaKodu: istek.PostaKodu ?? '',
      vergiDairesi: istek.VergiDairesi ?? '',
      vergiNo: istek.VergiNo ?? '',
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Şube güncellenemedi.'))
  }
}

type SubeApi = {
  subeId: number
  subeAdi: string
  subeKodu?: string
  yetkiliKisi?: string
  telefon?: string
  email?: string
  adres?: string
  il?: string
  ilce?: string
  postaKodu?: string
  vergiDairesi?: string
  vergiNo?: string
  aktifMi: boolean
}

function subeleriCevir(veri: SubeApi[]): FirmaOturumSube[] {
  return veri.map((s) => ({
    SubeId: s.subeId,
    SubeAdi: s.subeAdi,
    SubeKodu: s.subeKodu ?? '',
    YetkiliKisi: s.yetkiliKisi ?? '',
    Telefon: s.telefon ?? '',
    Email: s.email ?? '',
    Adres: s.adres ?? '',
    Il: s.il ?? '',
    Ilce: s.ilce ?? '',
    PostaKodu: s.postaKodu ?? '',
    VergiDairesi: s.vergiDairesi ?? '',
    VergiNo: s.vergiNo ?? '',
    AktifMi: s.aktifMi,
  }))
}
