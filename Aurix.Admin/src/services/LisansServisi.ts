import type { Lisans, LisansGuncelleIstek, LisansOlusturIstek } from '../models/Lisans'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type LisansApiYaniti = {
  id: number
  firmaId: number
  firmaAdi: string
  lisansPaketiId: string
  paketAdi: string
  baslangicTarihi: string
  bitisTarihi: string
  maksimumKullaniciSayisi: number
  maxSubeSayisi: number
  modulListesi: string[]
  aktifMi: boolean
  olusturmaTarihi: string
}

function lisansaCevir(kayit: LisansApiYaniti): Lisans {
  return {
    Id: kayit.id,
    FirmaId: kayit.firmaId,
    FirmaAdi: kayit.firmaAdi,
    LisansPaketiId: kayit.lisansPaketiId,
    PaketAdi: kayit.paketAdi,
    BaslangicTarihi: kayit.baslangicTarihi,
    BitisTarihi: kayit.bitisTarihi,
    MaksimumKullaniciSayisi: kayit.maksimumKullaniciSayisi,
    MaxSubeSayisi: kayit.maxSubeSayisi,
    ModulListesi: kayit.modulListesi ?? [],
    AktifMi: kayit.aktifMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
  }
}

async function yanitiOku(yanit: Response, hataMesaji: string): Promise<LisansApiYaniti> {
  if (!yanit.ok) {
    const metin = await yanit.text()
    throw new Error(metin || hataMesaji)
  }

  return (await apiGovdeOku<LisansApiYaniti>(yanit))
}

export async function lisanslariGetir(sayfa = 1, sayfaBoyutu = 100): Promise<Lisans[]> {
  const yanit = await apiIstek(`/api/lisans?${sayfalamaQuery({ sayfa, sayfaBoyutu })}`)
  if (!yanit.ok) {
    throw new Error('Lisanslar alınamadı.')
  }

  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<LisansApiYaniti>(ham as never).veriler.map(lisansaCevir)
}

export async function lisansGetir(id: number): Promise<Lisans> {
  const yanit = await apiIstek(`/api/lisans/${id}`)
  const kayit = await yanitiOku(yanit, 'Lisans detayı alınamadı.')
  return lisansaCevir(kayit)
}

export async function lisansOlustur(istek: LisansOlusturIstek): Promise<Lisans> {
  const yanit = await apiIstek('/api/lisans', {
    method: 'POST',
    body: JSON.stringify({
      firmaId: istek.FirmaId,
      lisansPaketiId: istek.LisansPaketiId,
      baslangicTarihi: istek.BaslangicTarihi,
      bitisTarihi: istek.BitisTarihi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Lisans oluşturulamadı.')
  return lisansaCevir(kayit)
}

export async function lisansGuncelle(id: number, istek: LisansGuncelleIstek): Promise<Lisans> {
  const yanit = await apiIstek(`/api/lisans/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      firmaId: istek.FirmaId,
      lisansPaketiId: istek.LisansPaketiId,
      baslangicTarihi: istek.BaslangicTarihi,
      bitisTarihi: istek.BitisTarihi,
      aktifMi: istek.AktifMi,
    }),
  })

  const kayit = await yanitiOku(yanit, 'Lisans güncellenemedi.')
  return lisansaCevir(kayit)
}

export async function lisansPasifYap(id: number): Promise<Lisans> {
  const yanit = await apiIstek(`/api/lisans/${id}`, {
    method: 'DELETE',
  })

  const kayit = await yanitiOku(yanit, 'Lisans pasif yapılamadı.')
  return lisansaCevir(kayit)
}
