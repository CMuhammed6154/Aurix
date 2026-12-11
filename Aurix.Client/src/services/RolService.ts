import type { FirmaRol, FirmaRolSayfaYetki } from '../models/FirmaAyarlar'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku, apiHataOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type RolApi = {
  id: number
  rolAdi: string
  aciklama: string
  aktifMi: boolean
  olusturmaTarihi: string
  kullaniciSayisi: number
}

type RolSayfaYetkiApi = {
  sayfaId: number
  sayfaKodu: string
  sayfaAdi: string
  siraNo: number
  ustSayfaKodu?: string | null
  gorebilirMi: boolean
  degistirebilirMi: boolean
  ekleyebilirMi?: boolean
  guncelleyebilirMi?: boolean
  silebilirMi?: boolean
}

function rolCevir(r: RolApi): FirmaRol {
  return {
    Id: r.id,
    RolAdi: r.rolAdi,
    Aciklama: r.aciklama,
    AktifMi: r.aktifMi,
    OlusturmaTarihi: r.olusturmaTarihi,
    KullaniciSayisi: r.kullaniciSayisi,
  }
}

function sayfaYetkiCevir(y: RolSayfaYetkiApi): FirmaRolSayfaYetki {
  return {
    SayfaId: y.sayfaId,
    SayfaKodu: y.sayfaKodu,
    SayfaAdi: y.sayfaAdi,
    SiraNo: y.siraNo,
    UstSayfaKodu: y.ustSayfaKodu ?? null,
    GorebilirMi: y.gorebilirMi,
    DegistirebilirMi: y.degistirebilirMi,
    EkleyebilirMi: y.ekleyebilirMi ?? y.degistirebilirMi,
    GuncelleyebilirMi: y.guncelleyebilirMi ?? y.degistirebilirMi,
    SilebilirMi: y.silebilirMi ?? y.degistirebilirMi,
  }
}

export async function rolleriGetir(): Promise<FirmaRol[]> {
  const yanit = await apiIstek(`/api/rol?${sayfalamaQuery({ sayfa: 1, sayfaBoyutu: 100 })}`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Roller alınamadı.'))
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<RolApi>(ham as never).veriler.map(rolCevir)
}

export async function rolOlustur(istek: {
  RolAdi: string
  Aciklama: string
  AktifMi: boolean
}): Promise<FirmaRol> {
  const yanit = await apiIstek('/api/rol', {
    method: 'POST',
    body: JSON.stringify({
      rolAdi: istek.RolAdi,
      aciklama: istek.Aciklama,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rol oluşturulamadı.'))
  }
  return rolCevir((await apiGovdeOku<RolApi>(yanit)))
}

export async function rolGuncelle(
  id: number,
  istek: { RolAdi: string; Aciklama: string; AktifMi: boolean },
): Promise<FirmaRol> {
  const yanit = await apiIstek(`/api/rol/${id}`, {
    method: 'PUT',
    body: JSON.stringify({
      rolAdi: istek.RolAdi,
      aciklama: istek.Aciklama,
      aktifMi: istek.AktifMi,
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rol güncellenemedi.'))
  }
  return rolCevir((await apiGovdeOku<RolApi>(yanit)))
}

export async function rolSil(id: number): Promise<void> {
  const yanit = await apiIstek(`/api/rol/${id}`, { method: 'DELETE' })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rol silinemedi.'))
  }
}

export async function rolSayfaYetkileriniGetir(rolId: number): Promise<FirmaRolSayfaYetki[]> {
  const yanit = await apiIstek(`/api/rol/${rolId}/yetkiler`)
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rol yetkileri alınamadı.'))
  }
  return ((await apiGovdeOku<RolSayfaYetkiApi[]>(yanit))).map(sayfaYetkiCevir)
}

export async function rolSayfaYetkileriniKaydet(
  rolId: number,
  sayfaYetkileri: {
    SayfaId: number
    GorebilirMi: boolean
    DegistirebilirMi: boolean
    EkleyebilirMi: boolean
    GuncelleyebilirMi: boolean
    SilebilirMi: boolean
  }[],
): Promise<FirmaRolSayfaYetki[]> {
  const yanit = await apiIstek(`/api/rol/${rolId}/yetkiler`, {
    method: 'PUT',
    body: JSON.stringify({
      sayfaYetkileri: sayfaYetkileri.map((s) => ({
        sayfaId: s.SayfaId,
        gorebilirMi: s.GorebilirMi,
        degistirebilirMi: s.DegistirebilirMi,
        ekleyebilirMi: s.EkleyebilirMi,
        guncelleyebilirMi: s.GuncelleyebilirMi,
        silebilirMi: s.SilebilirMi,
      })),
    }),
  })
  if (!yanit.ok) {
    throw new Error(await apiHataOku(yanit, 'Rol yetkileri kaydedilemedi.'))
  }
  return ((await apiGovdeOku<RolSayfaYetkiApi[]>(yanit))).map(sayfaYetkiCevir)
}
