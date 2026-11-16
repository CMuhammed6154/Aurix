import type {
  LisansPaketi,
  LisansPaketiGuncelleIstek,
  LisansPaketiOlusturIstek,
} from '../models/LisansPaketi'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type LisansPaketiApi = {
  id: string
  paketAdi: string
  aciklama: string
  maksimumKullaniciSayisi: number
  maksimumSubeSayisi: number
  modulListesi: string[]
  aktifMi: boolean
  olusturmaTarihi: string
  guncellemeTarihi: string | null
}

function cevir(kayit: LisansPaketiApi): LisansPaketi {
  return {
    Id: kayit.id,
    PaketAdi: kayit.paketAdi,
    Aciklama: kayit.aciklama,
    MaksimumKullaniciSayisi: kayit.maksimumKullaniciSayisi,
    MaksimumSubeSayisi: kayit.maksimumSubeSayisi,
    ModulListesi: kayit.modulListesi ?? [],
    AktifMi: kayit.aktifMi,
    OlusturmaTarihi: kayit.olusturmaTarihi,
    GuncellemeTarihi: kayit.guncellemeTarihi,
  }
}

async function hataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = (await yanit.text()).trim()
    if (!metin) {
      return varsayilan
    }
    if (metin.startsWith('"') && metin.endsWith('"')) {
      return JSON.parse(metin) as string
    }
    return metin
  } catch {
    return varsayilan
  }
}

/** Kanonik modül kod listesi (backend LisansModulYardimcisi.VarsayilanModuller ile aynı kaynak). */
export async function lisansPaketiModulleriniGetir(): Promise<string[]> {
  const yanit = await apiIstek('/api/lisans-paketleri/moduller')
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Modül listesi alınamadı.'))
  }
  return (await apiGovdeOku<string[]>(yanit)) ?? []
}

export async function lisansPaketleriniGetir(sadeceAktif = false): Promise<LisansPaketi[]> {
  const yanit = await apiIstek(
    `/api/lisans-paketleri?${sayfalamaQuery({ sayfa: 1, sayfaBoyutu: 100, sadeceAktif })}`,
  )
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketleri alınamadı.'))
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<LisansPaketiApi>(ham as never).veriler.map(cevir)
}

export async function lisansPaketiGetir(id: string): Promise<LisansPaketi> {
  const yanit = await apiIstek(`/api/lisans-paketleri/${id}`)
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketi alınamadı.'))
  }
  return cevir((await apiGovdeOku<LisansPaketiApi>(yanit)))
}

export async function lisansPaketiOlustur(istek: LisansPaketiOlusturIstek): Promise<LisansPaketi> {
  const yanit = await apiIstek('/api/lisans-paketleri', {
    method: 'POST',
    body: JSON.stringify({
      paketAdi: istek.PaketAdi,
      aciklama: istek.Aciklama,
      maksimumKullaniciSayisi: istek.MaksimumKullaniciSayisi,
      maksimumSubeSayisi: istek.MaksimumSubeSayisi,
      modulListesi: istek.ModulListesi,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketi oluşturulamadı.'))
  }
  return cevir((await apiGovdeOku<LisansPaketiApi>(yanit)))
}

export async function lisansPaketiGuncelle(
  id: string,
  istek: LisansPaketiGuncelleIstek,
): Promise<LisansPaketi> {
  const yanit = await apiIstek(`/api/lisans-paketleri/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      paketAdi: istek.PaketAdi,
      aciklama: istek.Aciklama,
      maksimumKullaniciSayisi: istek.MaksimumKullaniciSayisi,
      maksimumSubeSayisi: istek.MaksimumSubeSayisi,
      modulListesi: istek.ModulListesi,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketi güncellenemedi.'))
  }
  return cevir((await apiGovdeOku<LisansPaketiApi>(yanit)))
}

export async function lisansPaketiPasifYap(id: string): Promise<LisansPaketi> {
  const yanit = await apiIstek(`/api/lisans-paketleri/${id}/pasif`, { method: 'PUT' })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketi pasif yapılamadı.'))
  }
  return cevir((await apiGovdeOku<LisansPaketiApi>(yanit)))
}

export async function lisansPaketiSil(id: string): Promise<void> {
  const yanit = await apiIstek(`/api/lisans-paketleri/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await hataOku(yanit, 'Lisans paketi silinemedi.'))
  }
}
