import type {
  FirmaKullanici,
  FirmaKullaniciGuncelle,
  FirmaKullaniciOlustur,
  FirmaOturumSube,
} from '../models/FirmaAyarlar'
import { apiHataOku, apiIstek } from './apiIstemci'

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
  const yanit = await apiIstek('/api/kullanici')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcılar alınamadı.'))
  }
  const veri = (await yanit.json()) as KullaniciApi[]
  return veri.map(cevir)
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
  return cevir((await yanit.json()) as KullaniciApi)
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
  return cevir((await yanit.json()) as KullaniciApi)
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

export async function kullaniciPasifYap(id: number): Promise<FirmaKullanici> {
  const yanit = await apiIstek(`/api/kullanici/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Kullanıcı pasif yapılamadı.'))
  }
  return cevir((await yanit.json()) as KullaniciApi)
}

export async function firmaSubeleriniGetir(): Promise<FirmaOturumSube[]> {
  const yanit = await apiIstek('/api/firma-oturum/subeler')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Şubeler alınamadı.'))
  }
  const veri = (await yanit.json()) as { subeId: number; subeAdi: string; aktifMi: boolean }[]
  return veri.map((s) => ({
    SubeId: s.subeId,
    SubeAdi: s.subeAdi,
    AktifMi: s.aktifMi,
  }))
}
