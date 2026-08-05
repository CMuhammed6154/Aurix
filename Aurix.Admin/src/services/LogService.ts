import type { SistemLog, SistemLogFiltre } from '../models/SistemLog'
import { apiIstek } from './apiIstemci'
import { apiGovdeOku } from './apiGovde'
import { sayfalamaOku, sayfalamaQuery } from './sayfalama'

type SistemLogApi = {
  id: string
  firmaId: number | null
  firmaAdi: string | null
  kullaniciId: number | null
  kullaniciAdi: string
  islem: string
  modul: string
  aciklama: string
  ipAdresi: string
  tarayiciBilgisi: string
  basariliMi: boolean
  olusturmaTarihi: string
}

function cevir(l: SistemLogApi): SistemLog {
  return {
    Id: l.id,
    FirmaId: l.firmaId,
    FirmaAdi: l.firmaAdi,
    KullaniciId: l.kullaniciId,
    KullaniciAdi: l.kullaniciAdi,
    Islem: l.islem,
    Modul: l.modul,
    Aciklama: l.aciklama,
    IpAdresi: l.ipAdresi,
    TarayiciBilgisi: l.tarayiciBilgisi,
    BasariliMi: l.basariliMi,
    OlusturmaTarihi: l.olusturmaTarihi,
  }
}

function filtreQuery(filtre: SistemLogFiltre, sayfa = 1, sayfaBoyutu = 100): string {
  return sayfalamaQuery({
    sayfa,
    sayfaBoyutu,
    baslangicTarihi: filtre.BaslangicTarihi,
    bitisTarihi: filtre.BitisTarihi,
    firmaId: filtre.FirmaId !== undefined && filtre.FirmaId !== '' ? filtre.FirmaId : undefined,
    modul: filtre.Modul?.trim(),
    kullaniciAdi: filtre.KullaniciAdi?.trim(),
    basariliMi:
      filtre.BasariliMi === 'true' || filtre.BasariliMi === 'false'
        ? filtre.BasariliMi
        : undefined,
  })
}

export async function sistemLoglariGetir(
  filtre: SistemLogFiltre = {},
  sayfaBoyutu = 100,
): Promise<SistemLog[]> {
  const yanit = await apiIstek(`/api/sistem-loglari?${filtreQuery(filtre, 1, sayfaBoyutu)}`)
  if (!yanit.ok) {
    throw new Error('Sistem logları alınamadı.')
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<SistemLogApi>(ham as never).veriler.map(cevir)
}

export async function sistemLogDetayGetir(id: string): Promise<SistemLog> {
  const yanit = await apiIstek(`/api/sistem-loglari/${id}`)
  if (!yanit.ok) {
    throw new Error('Log detayı alınamadı.')
  }
  return cevir((await apiGovdeOku<SistemLogApi>(yanit)))
}

export async function firmaLoglariGetir(firmaId: number, sayfaBoyutu = 100): Promise<SistemLog[]> {
  const yanit = await apiIstek(
    `/api/sistem-loglari/firma/${firmaId}?${sayfalamaQuery({ sayfa: 1, sayfaBoyutu })}`,
  )
  if (!yanit.ok) {
    throw new Error('Firma logları alınamadı.')
  }
  const ham = await apiGovdeOku(yanit)
  return sayfalamaOku<SistemLogApi>(ham as never).veriler.map(cevir)
}
