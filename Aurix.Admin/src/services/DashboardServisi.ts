import type { Dashboard } from '../models/Dashboard'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'

type DashboardApiYaniti = {
  toplamFirma: number
  aktifFirma: number
  pasifFirma: number
  toplamSistemYoneticisi: number
  aktifLisans: number
  yaklasanLisanslar: {
    firmaId: number
    firmaAdi: string
    paketAdi: string
    bitisTarihi: string
    aktifMi: boolean
  }[]
  sonFirmalar: {
    firmaAdi: string
    altAlanAdi: string
    aktifMi: boolean
    olusturmaTarihi: string
  }[]
  sonSistemIslemleri: {
    id: string
    islem: string
    aciklama: string
    olusturmaTarihi: string
    kullaniciAdi: string
  }[]
}

export async function dashboardGetir(): Promise<Dashboard> {
  const yanit = await apiIstek('/api/dashboard')
  if (!yanit.ok) {
    throw new Error('Dashboard verileri alınamadı.')
  }

  const veri = (await apiGovdeOku<DashboardApiYaniti>(yanit))

  return {
    ToplamFirma: Number(veri?.toplamFirma ?? 0),
    AktifFirma: Number(veri?.aktifFirma ?? 0),
    PasifFirma: Number(veri?.pasifFirma ?? 0),
    ToplamSistemYoneticisi: Number(veri?.toplamSistemYoneticisi ?? 0),
    AktifLisans: Number(veri?.aktifLisans ?? 0),
    YaklasanLisanslar: (veri?.yaklasanLisanslar ?? []).map((l) => ({
      FirmaId: l.firmaId,
      FirmaAdi: l.firmaAdi,
      PaketAdi: l.paketAdi,
      BitisTarihi: l.bitisTarihi,
      AktifMi: l.aktifMi,
    })),
    SonFirmalar: (veri?.sonFirmalar ?? []).map((f) => ({
      FirmaAdi: f.firmaAdi,
      AltAlanAdi: f.altAlanAdi,
      AktifMi: f.aktifMi,
      OlusturmaTarihi: f.olusturmaTarihi,
    })),
    SonSistemIslemleri: (veri?.sonSistemIslemleri ?? []).map((l) => ({
      Id: l.id,
      Islem: l.islem,
      Aciklama: l.aciklama,
      OlusturmaTarihi: l.olusturmaTarihi,
      KullaniciAdi: l.kullaniciAdi,
    })),
  }
}
