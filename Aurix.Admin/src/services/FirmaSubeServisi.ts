import type {
  FirmaSube,
  FirmaSubeGuncelleIstek,
  FirmaSubeOlusturIstek,
} from '../models/FirmaSube'
import { apiIstek } from './apiIstemci'

type FirmaSubeApiYaniti = {
  id: number
  guid: string
  firmaId: number
  subeAdi: string
  subeKodu: string
  yetkiliKisi: string
  telefon: string
  email: string
  adres: string
  il: string
  ilce: string
  postaKodu: string
  vergiDairesi: string
  vergiNo: string
  aktifMi: boolean
  olusturmaTarihi: string
  guncellemeTarihi: string | null
}

function subeyeCevir(kayit: FirmaSubeApiYaniti): FirmaSube {
  return {
    Id: kayit.id,
    Guid: kayit.guid,
    FirmaId: kayit.firmaId,
    SubeAdi: kayit.subeAdi,
    SubeKodu: kayit.subeKodu ?? '',
    YetkiliKisi: kayit.yetkiliKisi ?? '',
    Telefon: kayit.telefon ?? '',
    Email: kayit.email ?? '',
    Adres: kayit.adres ?? '',
    Il: kayit.il ?? '',
    Ilce: kayit.ilce ?? '',
    PostaKodu: kayit.postaKodu ?? '',
    VergiDairesi: kayit.vergiDairesi ?? '',
    VergiNo: kayit.vergiNo ?? '',
    AktifMi: kayit.aktifMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    GuncellemeTarihi: kayit.guncellemeTarihi ?? null,
  }
}

async function yanitiOku(yanit: Response, hataMesaji: string): Promise<FirmaSubeApiYaniti> {
  if (!yanit.ok) {
    const metin = await yanit.text()
    throw new Error(metin || hataMesaji)
  }

  return (await yanit.json()) as FirmaSubeApiYaniti
}

export async function firmaSubeleriniGetir(firmaId: number): Promise<FirmaSube[]> {
  const yanit = await apiIstek(`/api/subeler?firmaId=${firmaId}`)
  if (!yanit.ok) {
    throw new Error('Şubeler alınamadı.')
  }

  const veri = (await yanit.json()) as FirmaSubeApiYaniti[]
  return veri.map(subeyeCevir)
}

export async function firmaSubeGetir(id: number): Promise<FirmaSube> {
  const yanit = await apiIstek(`/api/subeler/${id}`)
  const kayit = await yanitiOku(yanit, 'Şube detayı alınamadı.')
  return subeyeCevir(kayit)
}

export async function firmaSubeOlustur(istek: FirmaSubeOlusturIstek): Promise<FirmaSube> {
  const yanit = await apiIstek('/api/subeler', {
    method: 'POST',
    body: JSON.stringify({
      firmaId: istek.FirmaId,
      subeAdi: istek.SubeAdi,
      subeKodu: istek.SubeKodu,
      yetkiliKisi: istek.YetkiliKisi,
      telefon: istek.Telefon,
      email: istek.Email,
      adres: istek.Adres,
      il: istek.Il,
      ilce: istek.Ilce,
      postaKodu: istek.PostaKodu,
      vergiDairesi: istek.VergiDairesi,
      vergiNo: istek.VergiNo,
      aktifMi: istek.AktifMi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Şube oluşturulamadı.')
  return subeyeCevir(kayit)
}

export async function firmaSubeGuncelle(
  id: number,
  istek: FirmaSubeGuncelleIstek,
): Promise<FirmaSube> {
  const yanit = await apiIstek(`/api/subeler/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      subeAdi: istek.SubeAdi,
      subeKodu: istek.SubeKodu,
      yetkiliKisi: istek.YetkiliKisi,
      telefon: istek.Telefon,
      email: istek.Email,
      adres: istek.Adres,
      il: istek.Il,
      ilce: istek.Ilce,
      postaKodu: istek.PostaKodu,
      vergiDairesi: istek.VergiDairesi,
      vergiNo: istek.VergiNo,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Şube güncellenemedi.')
  return subeyeCevir(kayit)
}

export async function firmaSubeAktifYap(id: number): Promise<FirmaSube> {
  const yanit = await apiIstek(`/api/subeler/${id}/aktif`, {
    method: 'PATCH',
  })

  const kayit = await yanitiOku(yanit, 'Şube aktif yapılamadı.')
  return subeyeCevir(kayit)
}

export async function firmaSubePasifYap(id: number): Promise<FirmaSube> {
  const yanit = await apiIstek(`/api/subeler/${id}/pasif`, {
    method: 'PATCH',
  })

  const kayit = await yanitiOku(yanit, 'Şube pasif yapılamadı.')
  return subeyeCevir(kayit)
}
