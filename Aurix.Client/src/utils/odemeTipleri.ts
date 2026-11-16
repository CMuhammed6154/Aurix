/** Satış/Alış ödeme yöntemleri — backend SatisOdemeTipleri/AlisOdemeTipleri ile aynı kod değerleri. */
export const ODEME_TIPLERI = [
  { value: 'Nakit', label: 'Nakit' },
  { value: 'HavaleEft', label: 'Havale / EFT' },
  { value: 'KrediKarti', label: 'Kredi Kartı' },
  { value: 'Diger', label: 'Diğer' },
] as const

export type OdemeTipiKodu = (typeof ODEME_TIPLERI)[number]['value']

export function odemeTipiEtiket(deger: string): string {
  return ODEME_TIPLERI.find((o) => o.value === deger)?.label ?? deger
}
