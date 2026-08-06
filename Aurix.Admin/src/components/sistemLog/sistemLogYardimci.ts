import type { SistemLogFiltre } from '../../models/SistemLog'

export const MODULLER = [
  'Kimlik',
  'Firma',
  'Lisans',
  'LisansPaketi',
  'Sube',
  'SistemYoneticisi',
  'Guncelleme',
  'Ayar',
  'Sistem',
  'Yedekleme',
]

export const bosFiltre: SistemLogFiltre = {
  BaslangicTarihi: '',
  BitisTarihi: '',
  FirmaId: '',
  Modul: '',
  KullaniciAdi: '',
  BasariliMi: '',
}

export const SONUC_SECENEKLERI = [
  { value: '', label: 'Tümü' },
  { value: 'true', label: 'Başarılı' },
  { value: 'false', label: 'Başarısız' },
]
