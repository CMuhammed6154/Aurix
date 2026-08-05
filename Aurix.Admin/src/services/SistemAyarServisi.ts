import type { SistemAyar, SistemAyarGuncelleIstek } from '../models/SistemAyar'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'

type SistemAyarApiYaniti = {
  id: number
  sistemAdi: string
  logo: string
  varsayilanLisansSuresi: number
}

function cevir(kayit: SistemAyarApiYaniti): SistemAyar {
  return {
    Id: kayit.id,
    SistemAdi: kayit.sistemAdi,
    Logo: kayit.logo,
    VarsayilanLisansSuresi: kayit.varsayilanLisansSuresi,
  }
}

export async function sistemAyarGetir(): Promise<SistemAyar> {
  const yanit = await apiIstek('/api/ayar')
  if (!yanit.ok) {
    throw new Error('Sistem ayarları alınamadı.')
  }
  return cevir((await apiGovdeOku<SistemAyarApiYaniti>(yanit)))
}

export async function sistemAyarGuncelle(istek: SistemAyarGuncelleIstek): Promise<SistemAyar> {
  const yanit = await apiIstek('/api/ayar', {
    method: 'PUT',
    body: JSON.stringify({
      sistemAdi: istek.SistemAdi,
      logo: istek.Logo,
      varsayilanLisansSuresi: istek.VarsayilanLisansSuresi,
    }),
  })
  if (!yanit.ok) {
    throw new Error((await yanit.text()) || 'Sistem ayarları kaydedilemedi.')
  }
  return cevir((await apiGovdeOku<SistemAyarApiYaniti>(yanit)))
}
