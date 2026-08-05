import type { FirmaAyar, FirmaAyarGuncelleIstek } from '../models/FirmaAyar'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

type FirmaAyarApiYaniti = {
  id: number
  firmaAdi: string
  kisaAd: string
  logoUrl: string
  vergiDairesi: string
  vergiNo: string
  telefon: string
  email: string
  webSitesi: string
  adres: string
  il: string
  ilce: string
  postaKodu: string
  varsayilanSubeId: number | null
  paraBirimi: string
  tarihFormati: string
  olusturmaTarihi: string
  guncellemeTarihi: string | null
}

function ayaraCevir(kayit: FirmaAyarApiYaniti): FirmaAyar {
  return {
    Id: kayit.id,
    FirmaAdi: kayit.firmaAdi ?? '',
    KisaAd: kayit.kisaAd ?? '',
    LogoUrl: kayit.logoUrl ?? '',
    VergiDairesi: kayit.vergiDairesi ?? '',
    VergiNo: kayit.vergiNo ?? '',
    Telefon: kayit.telefon ?? '',
    Email: kayit.email ?? '',
    WebSitesi: kayit.webSitesi ?? '',
    Adres: kayit.adres ?? '',
    Il: kayit.il ?? '',
    Ilce: kayit.ilce ?? '',
    PostaKodu: kayit.postaKodu ?? '',
    VarsayilanSubeId: kayit.varsayilanSubeId ?? null,
    ParaBirimi: kayit.paraBirimi || 'TRY',
    TarihFormati: kayit.tarihFormati || 'dd.MM.yyyy',
    OlusturmaTarihi: kayit.olusturmaTarihi,
    GuncellemeTarihi: kayit.guncellemeTarihi ?? null,
  }
}

export async function firmaAyarGetir(): Promise<FirmaAyar> {
  const yanit = await apiIstek('/api/firma-ayarlari')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Firma ayarları alınamadı.'))
  }

  return ayaraCevir((await apiGovdeOku<FirmaAyarApiYaniti>(yanit)))
}

export async function firmaAyarGuncelle(istek: FirmaAyarGuncelleIstek): Promise<FirmaAyar> {
  const yanit = await apiIstek('/api/firma-ayarlari', {
    method: 'PUT',
    body: JSON.stringify({
      firmaAdi: istek.FirmaAdi,
      kisaAd: istek.KisaAd,
      logoUrl: istek.LogoUrl,
      vergiDairesi: istek.VergiDairesi,
      vergiNo: istek.VergiNo,
      telefon: istek.Telefon,
      email: istek.Email,
      webSitesi: istek.WebSitesi,
      adres: istek.Adres,
      il: istek.Il,
      ilce: istek.Ilce,
      postaKodu: istek.PostaKodu,
      varsayilanSubeId: istek.VarsayilanSubeId,
      paraBirimi: istek.ParaBirimi,
      tarihFormati: istek.TarihFormati,
    }),
  })

  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Firma ayarları güncellenemedi.'))
  }

  return ayaraCevir((await apiGovdeOku<FirmaAyarApiYaniti>(yanit)))
}
