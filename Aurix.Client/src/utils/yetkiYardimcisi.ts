export const SayfaKodlari = {
  DASHBOARD: 'DASHBOARD',
  CARI: 'CARI',
  URUN: 'URUN',
  STOK: 'STOK',
  SATIS: 'SATIS',
  RAPOR: 'RAPOR',
  AYARLAR: 'AYARLAR',
} as const

export type SayfaKodu = (typeof SayfaKodlari)[keyof typeof SayfaKodlari]

export function sayfaGorebilirMi(
  yetkiler: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  return yetkiVarMi(yetkiler, `${sayfaKodu}_GORUNTULE`) || sayfaDegistirebilirMi(yetkiler, sayfaKodu)
}

export function sayfaDegistirebilirMi(
  yetkiler: string[] | undefined | null,
  sayfaKodu: string,
): boolean {
  return yetkiVarMi(yetkiler, `${sayfaKodu}_DUZENLE`)
}

export function yetkiVarMi(yetkiler: string[] | undefined | null, kod: string): boolean {
  if (!yetkiler || yetkiler.length === 0) {
    return false
  }
  return yetkiler.includes(kod)
}

/** Geriye uyumluluk: menü eski kodlarla da çalışabilir */
export const YetkiKodlari = {
  CARI_GORUNTULE: 'CARI_GORUNTULE',
  CARI_DUZENLE: 'CARI_DUZENLE',
  URUN_GORUNTULE: 'URUN_GORUNTULE',
  URUN_DUZENLE: 'URUN_DUZENLE',
  STOK_GORUNTULE: 'STOK_GORUNTULE',
  STOK_DUZENLE: 'STOK_DUZENLE',
  SATIS_GORUNTULE: 'SATIS_GORUNTULE',
  SATIS_DUZENLE: 'SATIS_DUZENLE',
  SATIS_YAP: 'SATIS_DUZENLE',
  RAPOR_GORUNTULE: 'RAPOR_GORUNTULE',
  AYARLAR_GORUNTULE: 'AYARLAR_GORUNTULE',
  AYARLAR_DUZENLE: 'AYARLAR_DUZENLE',
} as const
