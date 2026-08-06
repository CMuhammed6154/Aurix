import { CLIENT_TABAN_ADRESI } from '../../services/apiAyarlari'

export function firmaGirisAdresi(altAlanAdi: string): string {
  return `${CLIENT_TABAN_ADRESI}/login?altAlanAdi=${encodeURIComponent(altAlanAdi)}`
}

export type DurumFiltresi = 'tumu' | 'aktif' | 'pasif'

export const SAYFA_BOYUTU = 20
