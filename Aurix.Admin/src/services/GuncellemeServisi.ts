import type {
  Guncelleme,
  GuncellemeGuncelleIstek,
  GuncellemeOlusturIstek,
} from '../models/Guncelleme'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type GuncellemeApiYaniti = {
  id: number
  versiyon: string
  yayinTarihi: string
  aciklama: string
  aktifMi: boolean
}

function cevir(kayit: GuncellemeApiYaniti): Guncelleme {
  return {
    Id: kayit.id,
    Versiyon: kayit.versiyon,
    YayinTarihi: kayit.yayinTarihi,
    Aciklama: kayit.aciklama,
    AktifMi: kayit.aktifMi,
  }
}

async function oku(yanit: Response, hata: string): Promise<GuncellemeApiYaniti> {
  if (!yanit.ok) {
    throw new Error((await yanit.text()) || hata)
  }
  return (await apiGovdeOku<GuncellemeApiYaniti>(yanit))
}

export async function guncellemeleriGetir(): Promise<Guncelleme[]> {
  const yanit = await apiIstek(`/api/guncelleme?${sayfalamaQuery({ sayfa: 1, sayfaBoyutu: 100 })}`)
  if (!yanit.ok) {
    throw new Error('Güncellemeler alınamadı.')
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<GuncellemeApiYaniti>(ham as never).veriler.map(cevir)
}

export async function guncellemeGetir(id: number): Promise<Guncelleme> {
  const yanit = await apiIstek(`/api/guncelleme/${id}`)
  return cevir(await oku(yanit, 'Güncelleme alınamadı.'))
}

export async function guncellemeOlustur(istek: GuncellemeOlusturIstek): Promise<Guncelleme> {
  const yanit = await apiIstek('/api/guncelleme', {
    method: 'POST',
    body: JSON.stringify({
      versiyon: istek.Versiyon,
      yayinTarihi: istek.YayinTarihi,
      aciklama: istek.Aciklama,
      aktifMi: istek.AktifMi,
    }),
  })
  return cevir(await oku(yanit, 'Güncelleme oluşturulamadı.'))
}

export async function guncellemeGuncelle(
  id: number,
  istek: GuncellemeGuncelleIstek,
): Promise<Guncelleme> {
  const yanit = await apiIstek(`/api/guncelleme/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      versiyon: istek.Versiyon,
      yayinTarihi: istek.YayinTarihi,
      aciklama: istek.Aciklama,
      aktifMi: istek.AktifMi,
    }),
  })
  return cevir(await oku(yanit, 'Güncelleme kaydedilemedi.'))
}

export async function guncellemePasifYap(id: number): Promise<Guncelleme> {
  const yanit = await apiIstek(`/api/guncelleme/${id}`, { method: 'DELETE' })
  return cevir(await oku(yanit, 'Güncelleme pasif yapılamadı.'))
}
