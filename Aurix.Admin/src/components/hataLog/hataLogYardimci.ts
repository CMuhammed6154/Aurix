import type { HataLogFiltre } from '../../models/HataLog'

export const HataLogDurumlari = [
  { value: '', label: 'Tümü' },
  { value: 'Yeni', label: 'Yeni' },
  { value: 'Incelendi', label: 'İncelendi' },
  { value: 'Cozuldu', label: 'Çözüldü' },
  { value: 'GormezdenGelindi', label: 'Görmezden gelindi' },
]

export const bosHataLogFiltre: HataLogFiltre = {
  BaslangicTarihi: '',
  BitisTarihi: '',
  FirmaId: '',
  HataKodu: '',
  Durum: '',
}

export function hataLogDurumEtiket(durum: string): string {
  return HataLogDurumlari.find((x) => x.value === durum)?.label || durum
}
