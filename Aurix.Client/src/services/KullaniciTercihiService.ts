import type { KullaniciTercihi } from '../models/KullaniciTercihi'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'

type KullaniciTercihiApiYaniti = {
  kullaniciId: number
  tema: string
  yogunluk: string
}

function tercihiCevir(kayit: KullaniciTercihiApiYaniti): KullaniciTercihi {
  return {
    KullaniciId: kayit.kullaniciId,
    Tema: (kayit.tema || 'KlasikAltin') as KullaniciTercihi['Tema'],
    Yogunluk: (kayit.yogunluk || 'Normal') as KullaniciTercihi['Yogunluk'],
  }
}

export async function kullaniciTercihiGetir(): Promise<KullaniciTercihi> {
  const yanit = await apiIstek('/api/kullanici-tercihi')
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Görünüm tercihi alınamadı.'))
  }

  return tercihiCevir(await apiGovdeOku<KullaniciTercihiApiYaniti>(yanit))
}

export async function kullaniciTercihiGuncelle(
  tema: string,
  yogunluk: string,
): Promise<KullaniciTercihi> {
  const yanit = await apiIstek('/api/kullanici-tercihi', {
    method: 'PUT',
    body: JSON.stringify({ tema, yogunluk }),
  })

  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Görünüm tercihi kaydedilemedi.'))
  }

  return tercihiCevir(await apiGovdeOku<KullaniciTercihiApiYaniti>(yanit))
}
