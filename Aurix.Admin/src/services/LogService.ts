import type { SistemLog, SistemLogFiltre } from '../models/SistemLog'
import { apiIstek } from './apiIstemci'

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

function filtreQuery(filtre: SistemLogFiltre, adet = 200): string {
  const params = new URLSearchParams()
  params.set('adet', String(adet))
  if (filtre.BaslangicTarihi) {
    params.set('baslangicTarihi', filtre.BaslangicTarihi)
  }
  if (filtre.BitisTarihi) {
    params.set('bitisTarihi', filtre.BitisTarihi)
  }
  if (filtre.FirmaId !== undefined && filtre.FirmaId !== '') {
    params.set('firmaId', String(filtre.FirmaId))
  }
  if (filtre.Modul?.trim()) {
    params.set('modul', filtre.Modul.trim())
  }
  if (filtre.KullaniciAdi?.trim()) {
    params.set('kullaniciAdi', filtre.KullaniciAdi.trim())
  }
  if (filtre.BasariliMi === 'true' || filtre.BasariliMi === 'false') {
    params.set('basariliMi', filtre.BasariliMi)
  }
  return params.toString()
}

export async function sistemLoglariGetir(
  filtre: SistemLogFiltre = {},
  adet = 200,
): Promise<SistemLog[]> {
  const yanit = await apiIstek(`/api/sistem-loglari?${filtreQuery(filtre, adet)}`)
  if (!yanit.ok) {
    throw new Error('Sistem logları alınamadı.')
  }
  return ((await yanit.json()) as SistemLogApi[]).map(cevir)
}

export async function sistemLogDetayGetir(id: string): Promise<SistemLog> {
  const yanit = await apiIstek(`/api/sistem-loglari/${id}`)
  if (!yanit.ok) {
    throw new Error('Log detayı alınamadı.')
  }
  return cevir((await yanit.json()) as SistemLogApi)
}

export async function firmaLoglariGetir(firmaId: number, adet = 200): Promise<SistemLog[]> {
  const yanit = await apiIstek(`/api/sistem-loglari/firma/${firmaId}?adet=${adet}`)
  if (!yanit.ok) {
    throw new Error('Firma logları alınamadı.')
  }
  return ((await yanit.json()) as SistemLogApi[]).map(cevir)
}
